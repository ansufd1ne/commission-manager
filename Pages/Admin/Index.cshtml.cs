using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public DashboardStats Stats { get; set; } = new();
    public List<Demande> DernieresDemandes { get; set; } = new();
    public List<Facture> FacturesEnAttente { get; set; } = new();

    public class DashboardStats
    {
        public int ClientsActifs { get; set; }
        public int DemandesMois { get; set; }
        public int DemandesNouvelles { get; set; }
        public decimal CAMois { get; set; }
    }

    public async Task OnGetAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        
        Stats = new DashboardStats
        {
            ClientsActifs = await _context.Clients.CountAsync(c => c.Actif),
            DemandesMois = await _context.Demandes.CountAsync(d => d.DateDemande >= startOfMonth),
            DemandesNouvelles = await _context.Demandes.CountAsync(d => d.Statut == StatutDemande.Nouvelle),
            CAMois = await _context.Demandes
                .Where(d => d.Statut == StatutDemande.Gagnee && d.DateDemande >= startOfMonth && d.MontantFacture.HasValue)
                .SumAsync(d => d.MontantFacture ?? 0)
        };

        DernieresDemandes = await _context.Demandes
            .Include(d => d.Client)
            .OrderByDescending(d => d.DateDemande)
            .Take(10)
            .ToListAsync();

        FacturesEnAttente = await _context.Factures
            .Include(f => f.Client)
            .Where(f => f.Statut == StatutFacture.Envoyee)
            .OrderBy(f => f.DateEcheance)
            .Take(5)
            .ToListAsync();
    }
}