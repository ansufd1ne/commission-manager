using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Sites;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Site> Sites { get; set; } = new();

    public async Task OnGetAsync()
    {
        Sites = await _context.Sites
            .Include(s => s.Client)
            .OrderBy(s => s.Client.Nom)
            .ThenBy(s => s.Nom)
            .ToListAsync();
    }
}