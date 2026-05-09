using Microsoft.EntityFrameworkCore;
using SupportService.Models;

namespace SupportService.Data;

public class SupportDbContext : DbContext
{
    public SupportDbContext(DbContextOptions<SupportDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets { get; set; }
}