using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Demandes;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Demande Demande { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var demande = await _context.Demandes
            .Include(d => d.Client)
            .Include(d => d.Site)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (demande == null)
        {
            return NotFound();
        }

        Demande = demande;
        return Page();
    }
}