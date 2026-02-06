using CommissionManager.Data;
using CommissionManager.Models;
using CommissionManager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Factures;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly InvoiceService _invoiceService;

    public DetailsModel(ApplicationDbContext context, InvoiceService invoiceService)
    {
        _context = context;
        _invoiceService = invoiceService;
    }

    public Facture Facture { get; set; } = null!;
    public Commission? Commission { get; set; }
    public string InvoiceHtml { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var facture = await _context.Factures
            .Include(f => f.Client)
            .Include(f => f.Commission)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (facture == null)
        {
            return NotFound();
        }

        Facture = facture;
        Commission = facture.Commission;
        InvoiceHtml = _invoiceService.GenerateInvoiceHtml(facture, facture.Client, facture.Commission);

        return Page();
    }

    public async Task<IActionResult> OnPostMarkPaidAsync(int id)
    {
        await _invoiceService.MarkAsPaidAsync(id);
        return RedirectToPage("Details", new { id });
    }
}