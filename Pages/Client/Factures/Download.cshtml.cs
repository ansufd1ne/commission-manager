using CommissionManager.Data;
using CommissionManager.Models;
using CommissionManager.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CommissionManager.Pages.ClientPortal.Factures;

public class DownloadModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly InvoiceService _invoiceService;

    public DownloadModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager, InvoiceService invoiceService)
    {
        _context = context;
        _userManager = userManager;
        _invoiceService = invoiceService;
    }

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

        var html = _invoiceService.GenerateInvoiceHtml(facture, facture.Client, facture.Commission);
        var bytes = Encoding.UTF8.GetBytes(html);
        
        return File(bytes, "text/html", $"Facture_{facture.NumeroFacture}.html");
    }
}