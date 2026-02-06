using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.ClientPortal.Demandes;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public EditModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [BindProperty]
    public Demande Demande { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.ClientId == null)
        {
            return RedirectToPage("/Client/Index");
        }

        var demande = await _context.Demandes
            .FirstOrDefaultAsync(d => d.Id == id && d.ClientId == user.ClientId);

        if (demande == null)
        {
            return NotFound();
        }

        Demande = demande;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.ClientId == null)
        {
            return RedirectToPage("/Client/Index");
        }

        // Vérifier que la demande appartient bien au client
        var demandeToUpdate = await _context.Demandes
            .FirstOrDefaultAsync(d => d.Id == Demande.Id && d.ClientId == user.ClientId);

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