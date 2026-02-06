using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Models;

[Index(nameof(NumeroFacture), IsUnique = true)]
public class Facture
{
    public int Id { get; set; }
    
    [Required]
    public int ClientId { get; set; }
    
    public int? CommissionId { get; set; }
    
    [Required]
    [StringLength(50)]
    public string NumeroFacture { get; set; } = string.Empty;
    
    [Required]
    public decimal Montant { get; set; }
    
    public DateTime DateEmission { get; set; } = DateTime.UtcNow;
    
    public DateTime DateEcheance { get; set; }
    
    public StatutFacture Statut { get; set; } = StatutFacture.Brouillon;
    
    [StringLength(500)]
    public string? PdfPath { get; set; }
    
    // Navigation
    public Client Client { get; set; } = null!;
    public Commission? Commission { get; set; }
}