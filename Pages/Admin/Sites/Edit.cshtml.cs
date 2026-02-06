using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Sites;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Site Site { get; set; } = null!;

    public SelectList ClientsList { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var site = await _context.Sites.FindAsync(id);
        if (site == null)
        {
            return NotFound();
        }

        Site = site;
        await LoadClientsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadClientsAsync();
            return Page();
        }

        _context.Attach(Site).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Sites.AnyAsync(s => s.Id == Site.Id))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToPage("Index");
    }

    private async Task LoadClientsAsync()
    {
        var clients = await _context.Clients
            .OrderBy(c => c.Nom)
            .ToListAsync();
        
        ClientsList = new SelectList(clients, "Id", "Nom");
    }
}