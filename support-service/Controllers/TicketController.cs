using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using SupportService.Data;
using SupportService.DTOs;
using SupportService.Models;
using SupportService.Messaging;

namespace SupportService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketController : ControllerBase
{
    private readonly SupportDbContext _context;
    private readonly IDatabase _redis;

    public TicketController(
        SupportDbContext context,
        IConnectionMultiplexer redis)
    {
        _context = context;
        _redis = redis.GetDatabase();
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket(
        [FromHeader(Name = "X-Tenant-Id")] string tenantIdHeader,
        [FromBody] CreateTicketRequest request)
    {
        if (!Guid.TryParse(tenantIdHeader, out Guid tenantId))
            return BadRequest("Geçersiz veya eksik Tenant ID!");

        // Redis idempotency kontrolü
        if (!string.IsNullOrEmpty(request.IdempotencyKey))
        {
            var exists = await _redis.StringGetAsync(request.IdempotencyKey);

            if (!exists.IsNullOrEmpty)
            {
                return Ok(new
                {
                    Message = "Bu istek zaten işlendi (Redis Idempotency)."
                });
            }

            await _redis.StringSetAsync(
                request.IdempotencyKey,
                "processed",
                TimeSpan.FromHours(24)
            );
        }

        var deadline = DateTime.UtcNow.AddHours(24);

        int mockMultiplier = request.Urgency == 3 ? 2 : 1;

        var ticket = new Ticket
        {
            TenantId = tenantId,
            StudentId = "ogrenci-123",
            Subject = request.Subject,
            Urgency = request.Urgency,
            TenantPlanMultiplier = mockMultiplier,
            SlaDeadline = deadline,
            IdempotencyKey = request.IdempotencyKey
        };

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        var producer = new RabbitMQProducer();

        producer.SendTicketMessage(new
        {
            TicketId = ticket.Id,
            Subject = ticket.Subject,
            Status = "Created"
        });

        return Ok(new
        {
            Message = "Destek bileti başarıyla açıldı.",
            TicketId = ticket.Id,
            PriorityScore = ticket.CalculatePriorityScore()
        });
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetPrioritizedTickets(
        [FromHeader(Name = "X-Tenant-Id")] string tenantIdHeader)
    {
        if (!Guid.TryParse(tenantIdHeader, out Guid tenantId))
            return BadRequest("Geçersiz Tenant ID");

        var tickets = await _context.Tickets
            .Where(t => t.TenantId == tenantId)
            .ToListAsync();

        var sorted = tickets
            .Select(t => new
            {
                t.Subject,
                t.Urgency,
                PriorityScore = t.CalculatePriorityScore(),
                KalanSureSaat = (t.SlaDeadline - DateTime.UtcNow).TotalHours
            })
            .OrderByDescending(x => x.PriorityScore)
            .ToList();

        return Ok(sorted);
    }
}