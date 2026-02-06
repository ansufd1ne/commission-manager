using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Sites;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Site Site { get; set; } = null!;
    public List<Demande> Demandes { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var site = await _context.Sites
            .Include(s => s.Client)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (site == null)
        {
            return NotFound();
        }

        Site = site;
        
        Demandes = await _context.Demandes
            .Where(d => d.SiteId == id)
            .OrderByDescending(d => d.DateDemande)
            .Take(20)
            .ToListAsync();

        return Page();
    }
}