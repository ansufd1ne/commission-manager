using CommissionManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<Demande> Demandes => Set<Demande>();
    public DbSet<Commission> Commissions => Set<Commission>();
    public DbSet<Facture> Factures => Set<Facture>();
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Site - ApiKey unique index
        builder.Entity<Site>()
            .HasIndex(s => s.ApiKey)
            .IsUnique();
        
        // Demande - Index pour les requêtes fréquentes
        builder.Entity<Demande>()
            .HasIndex(d => new { d.ClientId, d.DateDemande });
        
        // Demande - Index sur Statut
        builder.Entity<Demande>()
            .HasIndex(d => d.Statut);
        
        // Commission - Unique per client/month/year
        builder.Entity<Commission>()
            .HasIndex(c => new { c.ClientId, c.Month, c.Year })
            .IsUnique();
        
        // Facture - NumeroFacture unique
        builder.Entity<Facture>()
            .HasIndex(f => f.NumeroFacture)
            .IsUnique();
        
        // Relations
        builder.Entity<Client>()
            .HasMany(c => c.Sites)
            .WithOne(s => s.Client)
            .HasForeignKey(s => s.ClientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Client>()
            .HasMany(c => c.Demandes)
            .WithOne(d => d.Client)
            .HasForeignKey(d => d.ClientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Client>()
            .HasMany(c => c.Commissions)
            .WithOne(co => co.Client)
            .HasForeignKey(co => co.ClientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Client>()
            .HasMany(c => c.Factures)
            .WithOne(f => f.Client)
            .HasForeignKey(f => f.ClientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Site>()
            .HasMany(s => s.Demandes)
            .WithOne(d => d.Site)
            .HasForeignKey(d => d.SiteId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Commission>()
            .HasOne(c => c.Facture)
            .WithOne(f => f.Commission)
            .HasForeignKey<Facture>(f => f.CommissionId);
        
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Client)
            .WithMany(c => c.Users)
            .HasForeignKey(u => u.ClientId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Decimal precision
        builder.Entity<Client>()
            .Property(c => c.TauxCommission)
            .HasPrecision(5, 2);
        
        builder.Entity<Demande>()
            .Property(d => d.MontantFacture)
            .HasPrecision(18, 2);
        
        builder.Entity<Commission>()
            .Property(c => c.TotalCA)
            .HasPrecision(18, 2);
        
        builder.Entity<Commission>()
            .Property(c => c.TotalCommission)
            .HasPrecision(18, 2);
        
        builder.Entity<Facture>()
            .Property(f => f.Montant)
            .HasPrecision(18, 2);
    }
}