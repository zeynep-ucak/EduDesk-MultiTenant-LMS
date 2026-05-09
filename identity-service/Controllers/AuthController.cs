using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IdentityService.Data;
using IdentityService.DTOs;
using IdentityService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace IdentityService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpGet("tenants")]
    public IActionResult GetTenants()
    {
        var tenants = _context.Tenants.Select(t => new { t.Id, t.Name }).ToList();
        return Ok(tenants);
    }

   [HttpPost("login")]
    public async Task<IActionResult> Login([FromHeader(Name = "X-Tenant-Id")] string tenantIdHeader, [FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(tenantIdHeader))
            return BadRequest("Tenant ID header eksik!");

        if (!Guid.TryParse(tenantIdHeader, out Guid tenantId))
            return BadRequest("Geçersiz Tenant ID!");

        _context.CurrentTenantId = tenantId;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized("Kullanıcı adı veya şifre hatalı.");

        var token = GenerateJwtToken(user);
        var refreshToken = Guid.NewGuid().ToString(); 

        return Ok(new { 
            AccessToken = token, 
            RefreshToken = refreshToken,
            ExpiresIn = 15 * 60 
        });
    } 
    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("tenantId", user.TenantId.ToString()),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}