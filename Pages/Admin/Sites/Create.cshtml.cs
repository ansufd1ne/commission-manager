using CommissionManager.Data;
using CommissionManager.Models;
using CommissionManager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Sites;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly ApiKeyService _apiKeyService;

    public CreateModel(ApplicationDbContext context, ApiKeyService apiKeyService)
    {
        _context = context;
        _apiKeyService = apiKeyService;
    }

    [BindProperty]
    public Site Site { get; set; } = new() { Actif = true };

    public SelectList ClientsList { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? clientId)
    {
        await LoadClientsAsync();
        
        if (clientId.HasValue)
        {
            Site.ClientId = clientId.Value;
        }
        
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadClientsAsync();
            return Page();
        }

        Site.ApiKey = _apiKeyService.GenerateApiKey();
        Site.DateCreation = DateTime.UtcNow;
        
        _context.Sites.Add(Site);
        await _context.SaveChangesAsync();

        return RedirectToPage("Details", new { id = Site.Id });
    }

    private async Task LoadClientsAsync()
    {
        var clients = await _context.Clients
            .Where(c => c.Actif)
            .OrderBy(c => c.Nom)
            .ToListAsync();
        
        ClientsList = new SelectList(clients, "Id", "Nom");
    }
}