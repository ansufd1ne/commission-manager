using CommissionManager.Data;
using CommissionManager.Models;
using CommissionManager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Commissions;

public class GenerateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly CommissionService _commissionService;

    public GenerateModel(ApplicationDbContext context, CommissionService commissionService)
    {
        _context = context;
        _commissionService = commissionService;
    }

    [BindProperty]
    public int Month { get; set; } = DateTime.Now.Month;

    [BindProperty]
    public int Year { get; set; } = DateTime.Now.Year;

    public List<Commission>? GeneratedCommissions { get; set; }
    public List<PreviewItem> PreviewData { get; set; } = new();

    public class PreviewItem
    {
        public string ClientNom { get; set; } = string.Empty;
        public int NbDemandes { get; set; }
        public decimal TotalCA { get; set; }
    }

    public async Task OnGetAsync()
    {
        await LoadPreviewAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        GeneratedCommissions = await _commissionService.GenerateCommissionsForMonthAsync(Month, Year);
        
        // Recharger les données des commissions avec les clients
        foreach (var commission in GeneratedCommissions)
        {
            await _context.Entry(commission).Reference(c => c.Client).LoadAsync();
        }
        
        await LoadPreviewAsync();
        return Page();
    }

    private async Task LoadPreviewAsync()
    {
        var startDate = new DateTime(Year, Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);

        PreviewData = await _context.Demandes
            .Where(d => d.Statut == StatutDemande.Gagnee
                && d.MontantFacture.HasValue
                && d.DateDemande >= startDate
                && d.DateDemande < endDate)
            .GroupBy(d => new { d.ClientId, d.Client.Nom })
            .Select(g => new PreviewItem
            {
                ClientNom = g.Key.Nom,
                NbDemandes = g.Count(),
                TotalCA = g.Sum(d => d.MontantFacture ?? 0)
            })
            .ToListAsync();
    }
}