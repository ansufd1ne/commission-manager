using CommissionManager.Data;
using CommissionManager.Models;
using CommissionManager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Commissions;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly InvoiceService _invoiceService;

    public DetailsModel(ApplicationDbContext context, InvoiceService invoiceService)
    {
        _context = context;
        _invoiceService = invoiceService;
    }

    public Commission Commission { get; set; } = null!;
    public List<Demande> Demandes { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var commission = await _context.Commissions
            .Include(c => c.Client)
            .Include(c => c.Facture)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (commission == null)
        {
            return NotFound();
        }

        Commission = commission;

        var startDate = new DateTime(commission.Year, commission.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);

        Demandes = await _context.Demandes
            .Where(d => d.ClientId == commission.ClientId
                && d.Statut == StatutDemande.Gagnee
                && d.MontantFacture.HasValue
                && d.DateDemande >= startDate
                && d.DateDemande < endDate)
            .OrderBy(d => d.DateDemande)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostGenerateInvoiceAsync(int commissionId)
    {
        await _invoiceService.GenerateInvoiceForCommissionAsync(commissionId);
        return RedirectToPage("Details", new { id = commissionId });
    }
}