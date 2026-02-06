using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Demandes;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var demandeToUpdate = await _context.Demandes.FindAsync(Demande.Id);
        if (demandeToUpdate == null)
        {
            return NotFound();
        }

        demandeToUpdate.Statut = Demande.Statut;
        demandeToUpdate.MontantFacture = Demande.MontantFacture;

        await _context.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}