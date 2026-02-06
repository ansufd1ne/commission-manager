using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommissionManager.Pages.Admin.Clients;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Client Client { get; set; } = new() { Actif = true, TauxCommission = 20m };

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Client.DateCreation = DateTime.UtcNow;
        _context.Clients.Add(Client);
        await _context.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}