using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.ClientPortal.Demandes;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public List<Demande> Demandes { get; set; } = new();
    
    [BindProperty(SupportsGet = true)]
    public StatutDemande? Statut { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public DateTime? DateDebut { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public DateTime? DateFin { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.ClientId == null)
        {
            return RedirectToPage("/Client/Index");
        }

        var query = _context.Demandes
            .Include(d => d.Site)
            .Where(d => d.ClientId == user.ClientId);

        if (Statut.HasValue)
        {
            query = query.Where(d => d.Statut == Statut.Value);
        }

        if (DateDebut.HasValue)
        {
            var start = DateTime.SpecifyKind(DateDebut.Value, DateTimeKind.Utc);
            query = query.Where(d => d.DateDemande >= start);
        }

        if (DateFin.HasValue)
        {
            var end = DateTime.SpecifyKind(DateFin.Value.AddDays(1), DateTimeKind.Utc);
            query = query.Where(d => d.DateDemande < end);
        }

        Demandes = await query
            .OrderByDescending(d => d.DateDemande)
            .Take(100)
            .ToListAsync();

        return Page();
    }
}