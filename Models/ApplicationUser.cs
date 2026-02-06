using Microsoft.AspNetCore.Identity;

namespace CommissionManager.Models;

public class ApplicationUser : IdentityUser
{
    public int? ClientId { get; set; }
    public string? DisplayName { get; set; }
    
    // Navigation
    public Client? Client { get; set; }
}