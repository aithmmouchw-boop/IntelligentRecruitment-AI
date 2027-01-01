using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Data;
using Recrutement.Web.Models;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Services;

public interface IAdminService
{
    Task<AdminDashboardViewModel> GetDashboardAsync();
    Task<List<UtilisateurRoleViewModel>> GetUtilisateursAsync();
    Task<(bool Succes, string Message)> CreerUtilisateurInterneAsync(CreerUtilisateurInterneViewModel model);
    Task<bool> ChangerRoleAsync(string userId, string nouveauRole, string adminId);
    Task<bool> BasculerVerrouillageAsync(string userId, string adminId);
}

public interface ITechnicienService
{
    Task<TechnicienDashboardViewModel> GetConsoleAsync();
    Task<bool> DebloquerCompteAsync(string userId, string techEmail, bool acteurEstAdmin);
    Task<(bool Succes, string Message)> EnvoyerLienReinitialisationAsync(string userId, Func<string, string, string?> creerLien, string techEmail);
    Task AjouterCompetenceAsync(string nom);
    Task<bool> SupprimerCompetenceAsync(int id, string motif, string acteur);
    Task AjouterLieuAsync(string ville);
    Task<bool> SupprimerLieuAsync(int id);
}

public class AdminService : IAdminService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public AdminService(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<AdminDashboardViewModel> GetDashboardAsync()
    {
        var maintenant = DateTimeOffset.UtcNow;
        return new AdminDashboardViewModel
        {
            TotalUtilisateurs = await _userManager.Users.CountAsync(),
            UtilisateursActifs = await _userManager.Users.CountAsync(u => !u.LockoutEnd.HasValue || u.LockoutEnd <= maintenant),
            TotalOffres = await _context.OffresEmploi.CountAsync(),
            OffresOuvertes = await _context.OffresEmploi.CountAsync(o => o.EstOuverte),
            TotalCandidatures = await _context.Candidatures.CountAsync(),
            TotalEvenementsAudit = await _context.JournauxSysteme.CountAsync()
        };
    }

    public async Task<List<UtilisateurRoleViewModel>> GetUtilisateursAsync()
    {
        var users = await _userManager.Users.OrderByDescending(u => u.DateInscription).ToListAsync();
        var list = new List<UtilisateurRoleViewModel>();

        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            list.Add(new UtilisateurRoleViewModel
            {
                Id = u.Id,
                NomComplet = $"{u.Prenom} {u.Nom}",
                Email = u.Email ?? "",
                Role = roles.FirstOrDefault() ?? Roles.Candidat,
                EstVerrouille = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow
            });
        }

        return list;
    }

    public async Task<(bool Succes, string Message)> CreerUtilisateurInterneAsync(CreerUtilisateurInterneViewModel model)
    {
        if (model.Role != Roles.Technicien && model.Role != Roles.Admin)
            return (false, "Seuls les rôles Technicien et Admin peuvent être créés ici.");

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true,
            Prenom = model.Prenom.Trim(),
            Nom = model.Nom.Trim(),
            ConsentementRgpd = true,
            DateInscription = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return (false, string.Join(" ", result.Errors.Select(e => e.Description)));

        var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return (false, string.Join(" ", roleResult.Errors.Select(e => e.Description)));
        }
        _context.JournauxSysteme.Add(new JournalSysteme
        {
            Niveau = "Info",
            Source = "AdminService",
            Message = $"Création du compte interne {model.Role} : {user.Email}"
        });
        await _context.SaveChangesAsync();

        return (true, $"Compte {model.Role} créé avec succès.");
    }

    public async Task<bool> ChangerRoleAsync(string userId, string nouveauRole, string adminId)
    {
        var rolesAutorises = new[] { Roles.Admin, Roles.Recruteur, Roles.Candidat, Roles.Technicien };
        if (userId == adminId || !rolesAutorises.Contains(nouveauRole, StringComparer.Ordinal)) return false;
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        var actuels = await _userManager.GetRolesAsync(user);
        if (actuels.Contains(Roles.Admin, StringComparer.Ordinal) && nouveauRole != Roles.Admin)
        {
            var admins = await _userManager.GetUsersInRoleAsync(Roles.Admin);
            if (admins.Count <= 1) return false;
        }
        var removeResult = await _userManager.RemoveFromRolesAsync(user, actuels);
        if (!removeResult.Succeeded) return false;

        var addResult = await _userManager.AddToRoleAsync(user, nouveauRole);
        if (addResult.Succeeded)
        {
            await _userManager.UpdateSecurityStampAsync(user);
            return true;
        }

        if (actuels.Count > 0)
            await _userManager.AddToRolesAsync(user, actuels);
        return false;
    }

    public async Task<bool> BasculerVerrouillageAsync(string userId, string adminId)
    {
        if (userId == adminId) return false;
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        var estVerrouille = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow;
        if (!estVerrouille && await _userManager.IsInRoleAsync(user, Roles.Admin))
        {
            var admins = await _userManager.GetUsersInRoleAsync(Roles.Admin);
            var adminsActifs = admins.Count(a => !a.LockoutEnd.HasValue || a.LockoutEnd <= DateTimeOffset.UtcNow);
            if (adminsActifs <= 1) return false;
        }
        user.LockoutEnd = estVerrouille ? null : DateTimeOffset.UtcNow.AddYears(100);
        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded && !estVerrouille)
            await _userManager.UpdateSecurityStampAsync(user);
        return result.Succeeded;
    }
}

public class TechnicienService : ITechnicienService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;
    private readonly IEmailService _emailService;

    public TechnicienService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env,
        IEmailService emailService)
    {
        _emailService = emailService;
        _context = context;
        _userManager = userManager;
        _env = env;
    }

    // Isolation stricte : aucune requête vers Candidatures, CV ou Entretiens
    public async Task<TechnicienDashboardViewModel> GetConsoleAsync()
    {
        var baseOk = await _context.Database.CanConnectAsync();
        var dossierStorage = Path.Combine(_env.ContentRootPath, "Storage", "cvs");
        var storageOk = Directory.Exists(dossierStorage);

        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var comptes = new List<CompteSupportViewModel>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            comptes.Add(new CompteSupportViewModel
            {
                Id = u.Id,
                NomComplet = $"{u.Prenom} {u.Nom}",
                Email = u.Email ?? "",
                Role = roles.FirstOrDefault() ?? "",
                EstVerrouille = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow
            });
        }

        return new TechnicienDashboardViewModel
        {
            BaseSqlConnectee = baseOk,
            EmailSmtpConfigure = _emailService.EstConfigure,
            EmailsJournalises = await _context.JournauxSysteme.CountAsync(j => j.Source == "EmailService"),
            StockageCvsDisponible = storageOk,
            Journaux = await _context.JournauxSysteme.AsNoTracking().OrderByDescending(j => j.Horodatage).Take(50).ToListAsync(),
            Comptes = comptes,
            Competences = await _context.Competences.AsNoTracking().OrderBy(c => c.Nom).ToListAsync(),
            Lieux = await _context.LieuxReference.AsNoTracking().OrderBy(l => l.Ville).ToListAsync()
        };
    }

    public async Task<bool> DebloquerCompteAsync(string userId, string techEmail, bool acteurEstAdmin)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        // Un technicien ne touche ni aux administrateurs ni aux blocages décidés par eux.
        if (!acteurEstAdmin && (await _userManager.IsInRoleAsync(user, Roles.Admin)
            || user.LockoutEnd > DateTimeOffset.UtcNow.AddYears(1)))
            return false;
        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded) return false;

        _context.JournauxSysteme.Add(new JournalSysteme
        {
            Niveau = "Info",
            Source = "TechnicienService",
            Message = $"Compte débloqué ({user.Email}) par {techEmail}"
        });
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Succes, string Message)> EnvoyerLienReinitialisationAsync(string userId, Func<string, string, string?> creerLien, string techEmail)
    {
        if (!_emailService.EstConfigure)
            return (false, "L'envoi d'e-mails n'est pas configuré (SMTP).");

        var user = await _userManager.FindByIdAsync(userId);
        if (user?.Email == null) return (false, "Utilisateur introuvable.");

        // Le technicien ne voit jamais le jeton : seul le titulaire de l'adresse le reçoit.
        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
        var lien = creerLien(user.Email, code);
        if (string.IsNullOrWhiteSpace(lien)) return (false, "Impossible de créer le lien.");

        try
        {
            await _emailService.EnvoyerEmailAsync(user.Email, "Réinitialisation de votre mot de passe",
                $"<p>Bonjour,</p><p><a href=\"{System.Net.WebUtility.HtmlEncode(lien)}\">Choisir un nouveau mot de passe</a></p>");
        }
        catch (Exception ex) when (ex is System.Net.Mail.SmtpException or InvalidOperationException or FormatException)
        {
            return (false, "Le message n'a pas pu être envoyé. Vérifiez la configuration SMTP.");
        }

        _context.JournauxSysteme.Add(new JournalSysteme
        {
            Niveau = "Info",
            Source = "TechnicienService",
            Message = $"Lien de réinitialisation envoyé à {user.Email} par {techEmail}"
        });
        await _context.SaveChangesAsync();
        return (true, $"Lien envoyé à {user.Email}.");
    }

    public async Task AjouterCompetenceAsync(string nom)
    {
        var clean = nom.Trim();
        if (string.IsNullOrEmpty(clean)) return;
        if (!await _context.Competences.AnyAsync(c => c.Nom == clean))
        {
            _context.Competences.Add(new Competence { Nom = clean });
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> SupprimerCompetenceAsync(int id, string motif, string acteur)
    {
        var comp = await _context.Competences.FindAsync(id);
        if (comp == null) return false;

        _context.Competences.Remove(comp);
        _context.JournauxSysteme.Add(new JournalSysteme
        {
            Niveau = "Warning",
            Source = "TechnicienService",
            Message = $"Compétence supprimée : {comp.Nom}. Motif : {motif.Trim()}. Action par : {acteur}."
        });
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task AjouterLieuAsync(string ville)
    {
        var clean = ville.Trim();
        if (string.IsNullOrEmpty(clean)) return;
        if (!await _context.LieuxReference.AnyAsync(l => l.Ville == clean))
        {
            _context.LieuxReference.Add(new LieuReference { Ville = clean });
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> SupprimerLieuAsync(int id)
    {
        var lieu = await _context.LieuxReference.FindAsync(id);
        if (lieu == null || await _context.OffresEmploi.AnyAsync(o => o.LieuReferenceId == id)) return false;
        _context.LieuxReference.Remove(lieu);
        await _context.SaveChangesAsync();
        return true;
    }
}
