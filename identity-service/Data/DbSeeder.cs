using IdentityService.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net; // Şifreleme kütüphanesi

namespace IdentityService.Data;

public static class DbSeeder
{
    public static void SeedData(AppDbContext context)
    {
        if (context.Tenants.Any()) return;

        var tenant = new Tenant 
        { 
            Id = Guid.NewGuid(), 
            Name = "EduDesk University", 
            Plan = "Enterprise" 
        };
        context.Tenants.Add(tenant);

       
        context.CurrentTenantId = tenant.Id; 
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword("Password123");

        var users = new List<User>
        {
            new User { Id = Guid.NewGuid(), TenantId = tenant.Id, Username = "admin1", Role = "Admin", PasswordHash = hashedPassword },
            new User { Id = Guid.NewGuid(), TenantId = tenant.Id, Username = "instructor1", Role = "Instructor", PasswordHash = hashedPassword },
            new User { Id = Guid.NewGuid(), TenantId = tenant.Id, Username = "instructor2", Role = "Instructor", PasswordHash = hashedPassword },
            new User { Id = Guid.NewGuid(), TenantId = tenant.Id, Username = "student1", Role = "Student", PasswordHash = hashedPassword },
            new User { Id = Guid.NewGuid(), TenantId = tenant.Id, Username = "student2", Role = "Student", PasswordHash = hashedPassword },
            new User { Id = Guid.NewGuid(), TenantId = tenant.Id, Username = "student3", Role = "Student", PasswordHash = hashedPassword },
            new User { Id = Guid.NewGuid(), TenantId = tenant.Id, Username = "support1", Role = "Support", PasswordHash = hashedPassword }
        };

        context.Users.AddRange(users);
        context.SaveChanges();
    }
}