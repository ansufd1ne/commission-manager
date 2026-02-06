using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Factures;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Facture> Factures { get; set; } = new();

    public async Task OnGetAsync()
    {
        Factures = await _context.Factures
            .Include(f => f.Client)
            .OrderByDescending(f => f.DateEmission)
            .ToListAsync();
    }
}