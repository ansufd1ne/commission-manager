using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Commissions;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Commission> Commissions { get; set; } = new();

    public async Task OnGetAsync()
    {
        Commissions = await _context.Commissions
            .Include(c => c.Client)
            .Include(c => c.Facture)
            .OrderByDescending(c => c.Year)
            .ThenByDescending(c => c.Month)
            .ThenBy(c => c.Client.Nom)
            .ToListAsync();
    }
}