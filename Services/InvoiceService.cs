using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Services;

public class InvoiceService
{
    private readonly ApplicationDbContext _context;
    
    public InvoiceService(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Facture> GenerateInvoiceForCommissionAsync(int commissionId)
    {
        var commission = await _context.Commissions
            .Include(c => c.Client)
            .Include(c => c.Facture)
            .FirstOrDefaultAsync(c => c.Id == commissionId);
        
        if (commission == null)
        {
            throw new ArgumentException("Commission non trouvée");
        }
        
        if (commission.Facture != null)
        {
            return commission.Facture;
        }
        
        // Générer un numéro de facture unique
        var numeroFacture = await GenerateInvoiceNumberAsync();
        
        var facture = new Facture
        {
            ClientId = commission.ClientId,
            CommissionId = commission.Id,
            NumeroFacture = numeroFacture,
            Montant = commission.TotalCommission,
            DateEmission = DateTime.UtcNow,
            DateEcheance = DateTime.UtcNow.AddDays(30),
            Statut = StatutFacture.Envoyee
        };
        
        _context.Factures.Add(facture);
        
        // Mettre à jour le statut de la commission
        commission.Statut = StatutCommission.Facturee;
        
        await _context.SaveChangesAsync();
        
        return facture;
    }
    
    private async Task<string> GenerateInvoiceNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var month = DateTime.UtcNow.Month;
        
        var count = await _context.Factures
            .CountAsync(f => f.DateEmission.Year == year && f.DateEmission.Month == month);
        
        return $"FAC-{year}{month:D2}-{(count + 1):D4}";
    }
    
    public string GenerateInvoiceHtml(Facture facture, Client client, Commission? commission)
    {
        var monthName = commission != null 
            ? new DateTime(commission.Year, commission.Month, 1).ToString("MMMM yyyy")
            : "N/A";
        
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Facture {facture.NumeroFacture}</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 40px; }}
        .header {{ display: flex; justify-content: space-between; margin-bottom: 40px; }}
        .company {{ font-size: 24px; font-weight: bold; color: #333; }}
        .invoice-title {{ font-size: 28px; color: #007bff; text-align: right; }}
        .invoice-number {{ color: #666; text-align: right; }}
        .section {{ margin: 20px 0; padding: 15px; background: #f8f9fa; border-radius: 5px; }}
        .section-title {{ font-weight: bold; margin-bottom: 10px; color: #333; }}
        table {{ width: 100%; border-collapse: collapse; margin: 20px 0; }}
        th, td {{ padding: 12px; text-align: left; border-bottom: 1px solid #ddd; }}
        th {{ background: #007bff; color: white; }}
        .total-row {{ font-weight: bold; font-size: 18px; background: #e9ecef; }}
        .footer {{ margin-top: 40px; padding-top: 20px; border-top: 2px solid #007bff; }}
        .payment-info {{ background: #d4edda; padding: 15px; border-radius: 5px; margin-top: 20px; }}
        @media print {{ body {{ margin: 20px; }} }}
    </style>
</head>
<body>
    <div class='header'>
        <div>
            <div class='company'>Commission Manager</div>
            <div>Votre partenaire digital</div>
            <div>contact@commissionmanager.local</div>
        </div>
        <div>
            <div class='invoice-title'>FACTURE</div>
            <div class='invoice-number'>{facture.NumeroFacture}</div>
        </div>
    </div>
    
    <div class='section'>
        <div class='section-title'>Facturé à :</div>
        <div><strong>{client.Nom}</strong></div>
        <div>{client.Email}</div>
        <div>{client.Telephone ?? ""}</div>
        <div>{client.Adresse ?? ""}</div>
    </div>
    
    <div style='display: flex; gap: 20px;'>
        <div class='section' style='flex: 1;'>
            <div class='section-title'>Date d'émission</div>
            <div>{facture.DateEmission:dd/MM/yyyy}</div>
        </div>
        <div class='section' style='flex: 1;'>
            <div class='section-title'>Date d'échéance</div>
            <div>{facture.DateEcheance:dd/MM/yyyy}</div>
        </div>
        <div class='section' style='flex: 1;'>
            <div class='section-title'>Période</div>
            <div>{monthName}</div>
        </div>
    </div>
    
    <table>
        <thead>
            <tr>
                <th>Description</th>
                <th style='text-align: right;'>CA Généré</th>
                <th style='text-align: right;'>Taux</th>
                <th style='text-align: right;'>Montant</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td>Commission sur chiffre d'affaires - {monthName}</td>
                <td style='text-align: right;'>{(commission?.TotalCA ?? 0):N2} €</td>
                <td style='text-align: right;'>{client.TauxCommission:N0} %</td>
                <td style='text-align: right;'>{facture.Montant:N2} €</td>
            </tr>
            <tr class='total-row'>
                <td colspan='3'>TOTAL À PAYER</td>
                <td style='text-align: right;'>{facture.Montant:N2} €</td>
            </tr>
        </tbody>
    </table>
    
    <div class='payment-info'>
        <div class='section-title'>Informations de paiement</div>
        <div>Virement bancaire : IBAN FR76 XXXX XXXX XXXX XXXX XXXX XXX</div>
        <div>BIC : XXXXXXXX</div>
        <div>Référence : {facture.NumeroFacture}</div>
    </div>
    
    <div class='footer'>
        <small>
            Commission Manager - SIRET : XXX XXX XXX XXXXX - TVA : FR XX XXX XXX XXX<br>
            Conditions de paiement : 30 jours date de facture. Pénalités de retard : 3x le taux d'intérêt légal.
        </small>
    </div>
</body>
</html>";
    }
    
    public async Task MarkAsPaidAsync(int factureId)
    {
        var facture = await _context.Factures
            .Include(f => f.Commission)
            .FirstOrDefaultAsync(f => f.Id == factureId);
        
        if (facture != null)
        {
            facture.Statut = StatutFacture.Payee;
            
            if (facture.Commission != null)
            {
                facture.Commission.Statut = StatutCommission.Payee;
            }
            
            await _context.SaveChangesAsync();
        }
    }
}