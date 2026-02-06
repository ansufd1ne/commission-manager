using System.ComponentModel.DataAnnotations;

namespace CommissionManager.Models;

public class Client
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Le nom est requis")]
    [StringLength(200)]
    public string Nom { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "L'email est requis")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;
    
    [Phone(ErrorMessage = "Téléphone invalide")]
    [StringLength(20)]
    public string? Telephone { get; set; }
    
    [StringLength(500)]
    public string? Adresse { get; set; }
    
    [Required]
    [Range(0, 100, ErrorMessage = "Le taux doit être entre 0 et 100")]
    public decimal TauxCommission { get; set; } = 20m;
    
    public bool Actif { get; set; } = true;
    
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public ICollection<Site> Sites { get; set; } = new List<Site>();
    public ICollection<Demande> Demandes { get; set; } = new List<Demande>();
    public ICollection<Commission> Commissions { get; set; } = new List<Commission>();
    public ICollection<Facture> Factures { get; set; } = new List<Facture>();
    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
}