using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Sites;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Site Site { get; set; } = null!;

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
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var site = await _context.Sites.FindAsync(Site.Id);
        if (site != null)
        {
            _context.Sites.Remove(site);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("Index");
    }
}