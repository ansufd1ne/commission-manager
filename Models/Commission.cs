using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Models;

[Index(nameof(ClientId), nameof(Month), nameof(Year), IsUnique = true)]
public class Commission
{
    public int Id { get; set; }
    
    [Required]
    public int ClientId { get; set; }
    
    [Required]
    [Range(1, 12)]
    public int Month { get; set; }
    
    [Required]
    [Range(2020, 2100)]
    public int Year { get; set; }
    
    public decimal TotalCA { get; set; }
    
    public decimal TotalCommission { get; set; }
    
    public StatutCommission Statut { get; set; } = StatutCommission.Brouillon;
    
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public Client Client { get; set; } = null!;
    public Facture? Facture { get; set; }
}