using CommissionManager.Models;
using Microsoft.AspNetCore.Identity;

namespace CommissionManager.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        
        // Créer la base de données si elle n'existe pas
        await context.Database.EnsureCreatedAsync();
        
        // Créer les rôles
        string[] roles = { "Admin", "ClientOwner", "ClientStaff" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        
        // Créer l'admin
        var adminEmail = configuration["AdminCredentials:Email"] ?? "admin@commissionmanager.local";
        var adminPassword = configuration["AdminCredentials:Password"] ?? "Admin123!";
        
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                DisplayName = "Administrateur",
                EmailConfirmed = true,
                ClientId = null
            };
            
            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
        
        // Créer un client de démo si aucun n'existe
        if (!context.Clients.Any())
        {
            var demoClient = new Client
            {
                Nom = "Restaurant Le Gourmet",
                Email = "contact@legourmet.fr",
                Telephone = "0123456789",
                Adresse = "123 Rue de la Cuisine, 75001 Paris",
                TauxCommission = 20m,
                Actif = true
            };
            context.Clients.Add(demoClient);
            await context.SaveChangesAsync();
            
            // Créer un site pour le client de démo
            var demoSite = new Site
            {
                ClientId = demoClient.Id,
                Nom = "Site Le Gourmet",
                Domaine = "www.legourmet.fr",
                ApiKey = Guid.NewGuid().ToString("N"),
                Actif = true
            };
            context.Sites.Add(demoSite);
            await context.SaveChangesAsync();
            
            // Créer un utilisateur client
            var clientUser = new ApplicationUser
            {
                UserName = "client@legourmet.fr",
                Email = "client@legourmet.fr",
                DisplayName = "Propriétaire Le Gourmet",
                EmailConfirmed = true,
                ClientId = demoClient.Id
            };
            
            var clientResult = await userManager.CreateAsync(clientUser, "Client123!");
            if (clientResult.Succeeded)
            {
                await userManager.AddToRoleAsync(clientUser, "ClientOwner");
            }
            
            // Créer quelques demandes de démo
            var demandes = new List<Demande>
            {
                new Demande
                {
                    ClientId = demoClient.Id,
                    SiteId = demoSite.Id,
                    Nom = "Jean Dupont",
                    Email = "jean.dupont@email.com",
                    Telephone = "0612345678",
                    TypeDemande = TypeDemande.Reservation,
                    Message = "Je souhaite réserver pour 4 personnes samedi soir.",
                    DateDemande = DateTime.UtcNow.AddDays(-5),
                    Statut = StatutDemande.Gagnee,
                    MontantFacture = 250m
                },
                new Demande
                {
                    ClientId = demoClient.Id,
                    SiteId = demoSite.Id,
                    Nom = "Marie Martin",
                    Email = "marie.martin@email.com",
                    Telephone = "0698765432",
                    TypeDemande = TypeDemande.Devis,
                    Message = "Demande de devis pour un événement d'entreprise (30 personnes).",
                    DateDemande = DateTime.UtcNow.AddDays(-3),
                    Statut = StatutDemande.EnCours,
                    MontantFacture = null
                },
                new Demande
                {
                    ClientId = demoClient.Id,
                    SiteId = demoSite.Id,
                    Nom = "Pierre Leroy",
                    Email = "pierre.leroy@email.com",
                    TypeDemande = TypeDemande.Contact,
                    Message = "Question sur vos horaires d'ouverture.",
                    DateDemande = DateTime.UtcNow.AddDays(-1),
                    Statut = StatutDemande.Nouvelle
                }
            };
            
            context.Demandes.AddRange(demandes);
            await context.SaveChangesAsync();
        }
    }
}