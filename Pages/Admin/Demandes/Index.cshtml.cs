using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Pages.Admin.Demandes;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Demande> Demandes { get; set; } = new();
    public List<Client> Clients { get; set; } = new();
    public FilterModel Filter { get; set; } = new();

    public class FilterModel
    {
        public int? ClientId { get; set; }
        public StatutDemande? Statut { get; set; }
        public DateTime? DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
    }

    public async Task OnGetAsync(int? clientId, StatutDemande? statut, DateTime? dateDebut, DateTime? dateFin)
    {
        Filter = new FilterModel
        {
            ClientId = clientId,
            Statut = statut,
            DateDebut = dateDebut,
            DateFin = dateFin
        };

        Clients = await _context.Clients.OrderBy(c => c.Nom).ToListAsync();

        var query = _context.Demandes
            .Include(d => d.Client)
            .Include(d => d.Site)
            .AsQueryable();

        if (clientId.HasValue)
        {
            query = query.Where(d => d.ClientId == clientId.Value);
        }

        if (statut.HasValue)
        {
            query = query.Where(d => d.Statut == statut.Value);
        }

        if (dateDebut.HasValue)
        {
            var start = DateTime.SpecifyKind(dateDebut.Value, DateTimeKind.Utc);
            query = query.Where(d => d.DateDemande >= start);
        }

        if (dateFin.HasValue)
        {
            var end = DateTime.SpecifyKind(dateFin.Value.AddDays(1), DateTimeKind.Utc);
            query = query.Where(d => d.DateDemande < end);
        }

        Demandes = await query
            .OrderByDescending(d => d.DateDemande)
            .Take(100)
            .ToListAsync();
    }
}