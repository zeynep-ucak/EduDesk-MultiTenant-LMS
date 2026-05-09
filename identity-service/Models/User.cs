namespace IdentityService.Models;

public class User
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; } 
    
    public string Username { get; set; } = string.Empty;
    
    public string PasswordHash { get; set; } = string.Empty; 
    
    public string Role { get; set; } = "Student";

    public Tenant? Tenant { get; set; } 
}