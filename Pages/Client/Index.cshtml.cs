using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.ClientPortal;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public Models.Client? Client { get; set; }
    public DashboardStats Stats { get; set; } = new();
    public List<Demande> DernieresDemandes { get; set; } = new();
    public List<Facture> DernieresFactures { get; set; } = new();

    public class DashboardStats
    {
        public int DemandesMois { get; set; }
        public int DemandesGagnees { get; set; }
        public decimal CAMois { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.ClientId == null)
        {
            return Page();
        }

        Client = await _context.Clients.FindAsync(user.ClientId);
        if (Client == null)
        {
            return Page();
        }

        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        Stats = new DashboardStats
        {
            DemandesMois = await _context.Demandes
                .CountAsync(d => d.ClientId == user.ClientId && d.DateDemande >= startOfMonth),
            DemandesGagnees = await _context.Demandes
                .CountAsync(d => d.ClientId == user.ClientId && d.Statut == StatutDemande.Gagnee && d.DateDemande >= startOfMonth),
            CAMois = await _context.Demandes
                .Where(d => d.ClientId == user.ClientId && d.Statut == StatutDemande.Gagnee && d.DateDemande >= startOfMonth && d.MontantFacture.HasValue)
                .SumAsync(d => d.MontantFacture ?? 0)
        };

        DernieresDemandes = await _context.Demandes
            .Where(d => d.ClientId == user.ClientId)
            .OrderByDescending(d => d.DateDemande)
            .Take(5)
            .ToListAsync();

        DernieresFactures = await _context.Factures
            .Where(f => f.ClientId == user.ClientId)
            .OrderByDescending(f => f.DateEmission)
            .Take(3)
            .ToListAsync();

        return Page();
    }
}