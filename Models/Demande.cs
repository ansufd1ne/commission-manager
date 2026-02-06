using System.ComponentModel.DataAnnotations;

namespace CommissionManager.Models;

public class Demande
{
    public int Id { get; set; }
    
    [Required]
    public int ClientId { get; set; }
    
    [Required]
    public int SiteId { get; set; }
    
    [Required(ErrorMessage = "Le nom est requis")]
    [StringLength(200)]
    public string Nom { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "L'email est requis")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string? Telephone { get; set; }
    
    public TypeDemande TypeDemande { get; set; } = TypeDemande.Contact;
    
    [StringLength(2000)]
    public string? Message { get; set; }
    
    public DateTime DateDemande { get; set; } = DateTime.UtcNow;
    
    public StatutDemande Statut { get; set; } = StatutDemande.Nouvelle;
    
    [Range(0, 1000000, ErrorMessage = "Le montant doit être positif")]
    public decimal? MontantFacture { get; set; }
    
    // Navigation
    public Client Client { get; set; } = null!;
    public Site Site { get; set; } = null!;
}