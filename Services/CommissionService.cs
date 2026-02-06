using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Services;

public class CommissionService
{
    private readonly ApplicationDbContext _context;
    
    public CommissionService(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<Commission>> GenerateCommissionsForMonthAsync(int month, int year)
    {
        var generatedCommissions = new List<Commission>();
        
        // Récupérer tous les clients actifs
        var clients = await _context.Clients
            .Where(c => c.Actif)
            .ToListAsync();
        
        foreach (var client in clients)
        {
            // Vérifier si une commission existe déjà
            var existingCommission = await _context.Commissions
                .FirstOrDefaultAsync(c => c.ClientId == client.Id && c.Month == month && c.Year == year);
            
            if (existingCommission != null)
            {
                continue; // Skip si déjà générée
            }
            
            // Calculer le CA du mois (demandes gagnées)
            var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = startDate.AddMonths(1);
            
            var totalCA = await _context.Demandes
                .Where(d => d.ClientId == client.Id
                    && d.Statut == StatutDemande.Gagnee
                    && d.MontantFacture.HasValue
                    && d.DateDemande >= startDate
                    && d.DateDemande < endDate)
                .SumAsync(d => d.MontantFacture ?? 0);
            
            if (totalCA > 0)
            {
                var commission = new Commission
                {
                    ClientId = client.Id,
                    Month = month,
                    Year = year,
                    TotalCA = totalCA,
                    TotalCommission = totalCA * (client.TauxCommission / 100),
                    Statut = StatutCommission.Generee,
                    GeneratedAt = DateTime.UtcNow
                };
                
                _context.Commissions.Add(commission);
                generatedCommissions.Add(commission);
            }
        }
        
        await _context.SaveChangesAsync();
        return generatedCommissions;
    }
    
    public async Task<Commission?> GetCommissionAsync(int id)
    {
        return await _context.Commissions
            .Include(c => c.Client)
            .Include(c => c.Facture)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}