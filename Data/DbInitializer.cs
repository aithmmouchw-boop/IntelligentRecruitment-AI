using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Models;

namespace Recrutement.Web.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var context = services.GetRequiredService<ApplicationDbContext>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        string[] roles = [Roles.Admin, Roles.Recruteur, Roles.Candidat, Roles.Technicien];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await SeedInternalUserAsync(
            userManager,
            logger,
            email: configuration["SeedUsers:AdminEmail"] ?? "admin.sirh@entreprise.fr",
            password: configuration["SeedUsers:AdminPassword"],
            prenom: "Hélène",
            nom: "Girard",
            role: Roles.Admin);

        await SeedInternalUserAsync(
            userManager,
            logger,
            email: configuration["SeedUsers:TechnicienEmail"] ?? "support.tech@entreprise.fr",
            password: configuration["SeedUsers:TechnicienPassword"],
            prenom: "Sami",
            nom: "Benali",
            role: Roles.Technicien);

        if (!await context.Competences.AnyAsync())
        {
            context.Competences.AddRange(
                new Competence { Nom = "C# / .NET 8" },
                new Competence { Nom = "MySQL" },
                new Competence { Nom = "Entity Framework Core" },
                new Competence { Nom = "ASP.NET Core MVC" },
                new Competence { Nom = "Bootstrap 5" },
                new Competence { Nom = "RGPD & Sécurité" }
            );
        }

        if (!await context.LieuxReference.AnyAsync())
        {
            context.LieuxReference.AddRange(
                new LieuReference { Ville = "Paris" },
                new LieuReference { Ville = "Lyon" },
                new LieuReference { Ville = "Nantes" },
                new LieuReference { Ville = "Bordeaux" },
                new LieuReference { Ville = "Toulouse" }
            );
        }

        if (!await context.JournauxSysteme.AnyAsync())
        {
            context.JournauxSysteme.Add(new JournalSysteme
            {
                Niveau = "Info",
                Source = "DbInitializer",
                Message = "Initialisation des rôles et listes de référence terminée."
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedInternalUserAsync(
        UserManager<ApplicationUser> userManager,
        ILogger logger,
        string email,
        string? password,
        string prenom,
        string nom,
        string role)
    {
        if (await userManager.FindByEmailAsync(email) != null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "Mot de passe absent dans user-secrets pour {Role} ({Email}). Utilisez 'dotnet user-secrets set'.",
                role, email);
            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Prenom = prenom,
            Nom = nom,
            ConsentementRgpd = true,
            DateInscription = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
