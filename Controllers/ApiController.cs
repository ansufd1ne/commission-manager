using CommissionManager.Data;
using CommissionManager.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommissionManager.Controllers;

[ApiController]
[Route("api")]
[EnableCors("AllowExternalSites")]
public class ApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ApiController> _logger;
    
    public ApiController(ApplicationDbContext context, ILogger<ApiController> logger)
    {
        _context = context;
        _logger = logger;
    }
    
    /// <summary>
    /// Endpoint pour collecter les demandes depuis les sites clients
    /// POST /api/collect
    /// </summary>
    [HttpPost("collect")]
    [Consumes("application/json", "application/x-www-form-urlencoded")]
    public async Task<IActionResult> Collect([FromForm] CollectRequest? formRequest, [FromBody] CollectRequest? jsonRequest)
    {
        var request = formRequest ?? jsonRequest;
        
        if (request == null)
        {
            return BadRequest(new { success = false, error = "Données manquantes" });
        }
        
        // Valider l'API Key
        if (string.IsNullOrWhiteSpace(request.ApiKey))
        {
            return BadRequest(new { success = false, error = "API Key manquante" });
        }
        
        // Trouver le site correspondant
        var site = await _context.Sites
            .Include(s => s.Client)
            .FirstOrDefaultAsync(s => s.ApiKey == request.ApiKey && s.Actif);
        
        if (site == null)
        {
            _logger.LogWarning("API Key invalide ou site inactif: {ApiKey}", request.ApiKey);
            return Unauthorized(new { success = false, error = "API Key invalide ou site inactif" });
        }
        
        if (!site.Client.Actif)
        {
            return Unauthorized(new { success = false, error = "Client inactif" });
        }
        
        // Valider les données requises
        if (string.IsNullOrWhiteSpace(request.Nom))
        {
            return BadRequest(new { success = false, error = "Le nom est requis" });
        }
        
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(new { success = false, error = "L'email est requis" });
        }
        
        // Parser le type de demande
        var typeDemande = TypeDemande.Contact;
        if (!string.IsNullOrWhiteSpace(request.TypeDemande))
        {
            if (Enum.TryParse<TypeDemande>(request.TypeDemande, true, out var parsed))
            {
                typeDemande = parsed;
            }
        }
        
        // Créer la demande
        var demande = new Demande
        {
            ClientId = site.ClientId,
            SiteId = site.Id,
            Nom = request.Nom.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Telephone = request.Telephone?.Trim(),
            TypeDemande = typeDemande,
            Message = request.Message?.Trim(),
            DateDemande = DateTime.UtcNow,
            Statut = StatutDemande.Nouvelle
        };
        
        _context.Demandes.Add(demande);
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Nouvelle demande créée: {DemandeId} pour le site {SiteId}", demande.Id, site.Id);
        
        return Ok(new { success = true, id = demande.Id });
    }
    
    /// <summary>
    /// Endpoint de test pour vérifier que l'API fonctionne
    /// GET /api/health
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "ok", timestamp = DateTime.UtcNow });
    }
}

public class CollectRequest
{
    [FromForm(Name = "api_key")]
    public string? ApiKey { get; set; }
    
    [FromForm(Name = "nom")]
    public string? Nom { get; set; }
    
    [FromForm(Name = "email")]
    public string? Email { get; set; }
    
    [FromForm(Name = "telephone")]
    public string? Telephone { get; set; }
    
    [FromForm(Name = "message")]
    public string? Message { get; set; }
    
    [FromForm(Name = "type_demande")]
    public string? TypeDemande { get; set; }
}