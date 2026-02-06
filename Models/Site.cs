using System.ComponentModel.DataAnnotations;

namespace CommissionManager.Models;

public class Site
{
    public int Id { get; set; }
    
    [Required]
    public int ClientId { get; set; }
    
    [Required(ErrorMessage = "Le nom du site est requis")]
    [StringLength(200)]
    public string Nom { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Le domaine est requis")]
    [StringLength(200)]
    public string Domaine { get; set; } = string.Empty;
    
    [Required]
    [StringLength(64)]
    public string ApiKey { get; set; } = string.Empty;
    
    public bool Actif { get; set; } = true;
    
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public Client Client { get; set; } = null!;
    public ICollection<Demande> Demandes { get; set; } = new List<Demande>();
}