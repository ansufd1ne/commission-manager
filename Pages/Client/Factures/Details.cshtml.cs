using CommissionManager.Data;
using CommissionManager.Models;
using CommissionManager.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.ClientPortal.Factures;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly InvoiceService _invoiceService;

    public DetailsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager, InvoiceService invoiceService)
    {
        _context = context;
        _userManager = userManager;
        _invoiceService = invoiceService;
    }

    public Facture Facture { get; set; } = null!;
    public string InvoiceHtml { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.ClientId == null)
        {
            return RedirectToPage("/Client/Index");
        }

        var facture = await _context.Factures
            .Include(f => f.Client)
            .Include(f => f.Commission)
            .FirstOrDefaultAsync(f => f.Id == id && f.ClientId == user.ClientId);

        if (facture == null)
        {
            return NotFound();
        }

        Facture = facture;
        InvoiceHtml = _invoiceService.GenerateInvoiceHtml(facture, facture.Client, facture.Commission);

        return Page();
    }
}