using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Data;
using Recrutement.Web.Models;
using Recrutement.Web.Services;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        IConfiguration configuration,
        IEmailService emailService)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _context = context;
        _configuration = configuration;
        _emailService = emailService;
    }

    private async Task<IActionResult> RedirectByRoleAsync(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, Roles.Admin))
            return RedirectToAction("Index", "Admin");
        if (await _userManager.IsInRoleAsync(user, Roles.Technicien))
            return RedirectToAction("Index", "Technicien");
        if (await _userManager.IsInRoleAsync(user, Roles.Recruteur))
            return RedirectToAction("TableauDeBordRecruteur", "Candidatures");
        if (await _userManager.IsInRoleAsync(user, Roles.Candidat))
            return RedirectToAction("Index", "Candidat");

        return RedirectToAction("Index", "Offres");
    }

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    public IActionResult MotDePasseOublie()
    {
        return View(new MotDePasseOublieViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MotDePasseOublie(MotDePasseOublieViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        if (!_emailService.EstConfigure)
        {
            ModelState.AddModelError(string.Empty,
                "L’envoi Gmail n’est pas configuré. Ajoutez les paramètres SMTP dans User Secrets puis réessayez.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user != null)
        {
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            var lien = Url.Action(nameof(ReinitialiserMotDePasse), "Account",
                new { email = user.Email, code }, Request.Scheme);
            if (!string.IsNullOrWhiteSpace(lien))
            {
                var lienEncode = System.Net.WebUtility.HtmlEncode(lien);
                var contenu = $"<p>Bonjour,</p><p>Pour choisir un nouveau mot de passe, ouvrez ce lien :</p><p><a href=\"{lienEncode}\">Réinitialiser mon mot de passe</a></p><p>Si vous n’avez pas demandé cette modification, ignorez ce message.</p>";
                try
                {
                    await _emailService.EnvoyerEmailAsync(user.Email!, "Réinitialisation de votre mot de passe", contenu);
                }
                catch (Exception ex) when (ex is System.Net.Mail.SmtpException or InvalidOperationException or FormatException)
                {
                    ModelState.AddModelError(string.Empty,
                        "Gmail n’a pas pu envoyer le message. Vérifiez l’adresse et le mot de passe d’application configurés.");
                    return View(model);
                }
            }
        }

        TempData["Info"] = "Si un compte correspond à cette adresse, un lien de réinitialisation vient d’être envoyé.";
        return RedirectToAction(nameof(ConfirmationMotDePasseOublie));
    }

    [AllowAnonymous]
    public IActionResult ConfirmationMotDePasseOublie() => View();

    [AllowAnonymous]
    public IActionResult ReinitialiserMotDePasse(string? email, string? code)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(code))
            return BadRequest();
        return View(new ReinitialiserMotDePasseViewModel { Email = email, Code = code });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReinitialiserMotDePasse(ReinitialiserMotDePasseViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Le lien de réinitialisation est invalide ou expiré.");
            return View(model);
        }

        var result = await _userManager.ResetPasswordAsync(user, model.Code, model.MotDePasse);
        if (result.Succeeded)
        {
            // Le lien reçu par e-mail prouve que l'adresse appartient à l'utilisateur.
            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);
            TempData["Success"] = "Votre mot de passe a été modifié. Vous pouvez vous connecter.";
            return RedirectToAction(nameof(Login));
        }

        ModelState.AddModelError(string.Empty, "Le lien de réinitialisation est invalide ou expiré.");
        return View(model);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            TempData["Success"] = "Connexion réussie.";
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            if (user != null) return await RedirectByRoleAsync(user);
            return RedirectToAction("Index", "Offres");
        }

        if (result.IsLockedOut)
            ModelState.AddModelError(string.Empty, "Compte temporairement verrouillé. Contactez le support technique.");
        else
            ModelState.AddModelError(string.Empty, "Adresse e-mail ou mot de passe incorrect.");

        return View(model);
    }

    [AllowAnonymous]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        var reservedEmails = new[]
        {
            _configuration["SeedUsers:AdminEmail"] ?? "admin.sirh@entreprise.fr",
            _configuration["SeedUsers:TechnicienEmail"] ?? "support.tech@entreprise.fr"
        };
        if (reservedEmails.Any(email => string.Equals(email, model.Email, StringComparison.OrdinalIgnoreCase)))
            ModelState.AddModelError(nameof(model.Email), "Cette adresse est réservée à un compte interne.");

        if (model.RoleChoisi != Roles.Candidat && model.RoleChoisi != Roles.Recruteur)
        {
            ModelState.AddModelError(nameof(model.RoleChoisi), "Rôle non autorisé à l'inscription publique.");
        }

        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            Prenom = model.Prenom.Trim(),
            Nom = model.Nom.Trim(),
            ConsentementRgpd = model.ConsentementRgpd,
            ProfilVisible = model.RoleChoisi == Roles.Candidat && model.ProfilVisible,
            AccrocheProfil = string.Empty,
            DateInscription = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            var roleResult = await _userManager.AddToRoleAsync(user, model.RoleChoisi);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }
            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["Success"] = $"Bienvenue {user.Prenom} ! Votre compte {model.RoleChoisi} a été créé.";
            return await RedirectByRoleAsync(user);
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [Authorize]
    public async Task<IActionResult> Profil()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        return View(await ChargerProfilAsync(user));
    }

    private async Task<ProfilCandidatViewModel> ChargerProfilAsync(ApplicationUser user)
    {
        var candidat = await _userManager.IsInRoleAsync(user, Roles.Candidat);
        if (!candidat) return new ProfilCandidatViewModel { Utilisateur = user };

        return new ProfilCandidatViewModel
        {
            Utilisateur = user,
            NombreConnexions = await _context.DemandesConnexion.CountAsync(request => request.Statut == StatutDemandeConnexion.Acceptee &&
                (request.ExpediteurId == user.Id || request.DestinataireId == user.Id)),
            Publications = await _context.PublicationsCandidats.AsNoTracking().Where(post => post.CandidatId == user.Id)
                .OrderByDescending(post => post.DatePublication).ToListAsync(),
            Competences = await _context.CompetencesProfil.AsNoTracking().Where(skill => skill.CandidatId == user.Id)
                .OrderBy(skill => skill.Nom).ToListAsync(),
            Experiences = await _context.ExperiencesProfessionnelles.AsNoTracking().Where(experience => experience.CandidatId == user.Id)
                .OrderByDescending(experience => experience.PosteActuel).ThenByDescending(experience => experience.DateDebut).ToListAsync(),
            Formations = await _context.FormationsCandidats.AsNoTracking().Where(education => education.CandidatId == user.Id)
                .OrderByDescending(education => education.DateDebut).ToListAsync()
        };
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AjouterPublication([Bind(Prefix = "NouvellePublication")] PublicationCandidatCreateViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (string.IsNullOrWhiteSpace(model.Contenu))
            ModelState.AddModelError("NouvellePublication.Contenu", "Le texte de la publication est obligatoire.");
        if (!ModelState.IsValid)
        {
            var page = await ChargerProfilAsync(user);
            page.NouvellePublication = model;
            return View(nameof(Profil), page);
        }

        var post = new PublicationCandidat
        {
            CandidatId = user.Id,
            Contenu = model.Contenu.Trim(),
            DatePublication = DateTime.UtcNow
        };
        _context.PublicationsCandidats.Add(post);
        await _context.SaveChangesAsync();

        if (user.ContenuProfilVisible)
        {
            var connectionIds = await _context.DemandesConnexion.AsNoTracking()
                .Where(connection => connection.Statut == StatutDemandeConnexion.Acceptee &&
                    (connection.ExpediteurId == user.Id || connection.DestinataireId == user.Id))
                .Select(connection => connection.ExpediteurId == user.Id ? connection.DestinataireId : connection.ExpediteurId)
                .Distinct()
                .ToListAsync();
            var notifications = connectionIds.Select(connectionId => new NotificationCandidat
            {
                DestinataireId = connectionId,
                ActeurId = user.Id,
                PublicationId = post.Id,
                Type = TypeNotificationCandidat.NouvellePublication,
                DateCreation = DateTime.UtcNow
            });
            _context.NotificationsCandidats.AddRange(notifications);
            await _context.SaveChangesAsync();
        }
        TempData["Success"] = "Votre publication a été ajoutée.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerPublication(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        var post = await _context.PublicationsCandidats.FirstOrDefaultAsync(item => item.Id == id && item.CandidatId == user.Id);
        if (post == null) return NotFound();
        _context.PublicationsCandidats.Remove(post);
        await _context.SaveChangesAsync();
        TempData["Success"] = "La publication a été supprimée.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AjouterCompetence([Bind(Prefix = "NouvelleCompetence")] CompetenceProfilCreateViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (!ModelState.IsValid)
        {
            var page = await ChargerProfilAsync(user);
            page.NouvelleCompetence = model;
            return View(nameof(Profil), page);
        }
        var nom = model.Nom.Trim();
        if (await _context.CompetencesProfil.AnyAsync(skill => skill.CandidatId == user.Id && skill.Nom.ToUpper() == nom.ToUpper()))
        {
            ModelState.AddModelError("NouvelleCompetence.Nom", "Cette compétence est déjà dans votre profil.");
            var page = await ChargerProfilAsync(user);
            page.NouvelleCompetence = model;
            return View(nameof(Profil), page);
        }

        _context.CompetencesProfil.Add(new CompetenceProfil { CandidatId = user.Id, Nom = nom, Niveau = model.Niveau });
        await _context.SaveChangesAsync();
        TempData["Success"] = "La compétence a été ajoutée.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerCompetence(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        var skill = await _context.CompetencesProfil.FirstOrDefaultAsync(item => item.Id == id && item.CandidatId == user.Id);
        if (skill == null) return NotFound();
        _context.CompetencesProfil.Remove(skill);
        await _context.SaveChangesAsync();
        TempData["Success"] = "La compétence a été retirée de votre profil.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AjouterExperience([Bind(Prefix = "NouvelleExperience")] ExperienceProfessionnelleCreateViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (!model.PosteActuel && model.DateFin.HasValue && model.DateFin.Value.Date < model.DateDebut.Date)
            ModelState.AddModelError("NouvelleExperience.DateFin", "La date de fin doit être après la date de début.");
        if (!ModelState.IsValid)
        {
            var page = await ChargerProfilAsync(user);
            page.NouvelleExperience = model;
            return View(nameof(Profil), page);
        }

        _context.ExperiencesProfessionnelles.Add(new ExperienceProfessionnelle
        {
            CandidatId = user.Id,
            Poste = model.Poste.Trim(),
            Entreprise = model.Entreprise.Trim(),
            Lieu = model.Lieu.Trim(),
            Description = model.Description.Trim(),
            DateDebut = model.DateDebut.Date,
            DateFin = model.PosteActuel ? null : model.DateFin?.Date,
            PosteActuel = model.PosteActuel
        });
        await _context.SaveChangesAsync();
        TempData["Success"] = "L’expérience a été ajoutée.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerExperience(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        var experience = await _context.ExperiencesProfessionnelles.FirstOrDefaultAsync(item => item.Id == id && item.CandidatId == user.Id);
        if (experience == null) return NotFound();
        _context.ExperiencesProfessionnelles.Remove(experience);
        await _context.SaveChangesAsync();
        TempData["Success"] = "L’expérience a été supprimée.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AjouterFormation([Bind(Prefix = "NouvelleFormation")] FormationCandidatCreateViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (model.DateFin.HasValue && model.DateFin.Value.Date < model.DateDebut.Date)
            ModelState.AddModelError("NouvelleFormation.DateFin", "La date de fin doit être après la date de début.");
        if (!ModelState.IsValid)
        {
            var page = await ChargerProfilAsync(user);
            page.NouvelleFormation = model;
            return View(nameof(Profil), page);
        }

        _context.FormationsCandidats.Add(new FormationCandidat
        {
            CandidatId = user.Id,
            Etablissement = model.Etablissement.Trim(),
            Diplome = model.Diplome.Trim(),
            Domaine = model.Domaine.Trim(),
            DateDebut = model.DateDebut.Date,
            DateFin = model.DateFin?.Date
        });
        await _context.SaveChangesAsync();
        TempData["Success"] = "La formation a été ajoutée.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerFormation(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        var education = await _context.FormationsCandidats.FirstOrDefaultAsync(item => item.Id == id && item.CandidatId == user.Id);
        if (education == null) return NotFound();
        _context.FormationsCandidats.Remove(education);
        await _context.SaveChangesAsync();
        TempData["Success"] = "La formation a été supprimée.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MettreAJourVisibiliteProfil(bool profilVisible, string? accrocheProfil)
    {
        if (accrocheProfil?.Length > 160)
        {
            TempData["Error"] = "La présentation ne peut pas dépasser 160 caractères.";
            return RedirectToAction(nameof(Profil));
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        user.ProfilVisible = profilVisible;
        user.AccrocheProfil = accrocheProfil?.Trim() ?? string.Empty;
        var result = await _userManager.UpdateAsync(user);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? (profilVisible ? "Votre profil apparaît maintenant dans la communauté candidat." : "Votre profil n'apparaît plus dans la communauté candidat.")
            : string.Join(" ", result.Errors.Select(error => error.Description));
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MettreAJourVisibiliteContenu(bool contenuProfilVisible)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        user.ContenuProfilVisible = contenuProfilVisible;
        var result = await _userManager.UpdateAsync(user);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? (contenuProfilVisible
                ? "Vos publications, compétences, formations et expériences sont maintenant visibles sur votre profil public."
                : "Vos publications, compétences, formations et expériences sont maintenant privées.")
            : string.Join(" ", result.Errors.Select(error => error.Description));
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerMonCompte()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (await _userManager.IsInRoleAsync(user, Roles.Admin))
        {
            TempData["Error"] = "Un compte Admin doit être supprimé par un autre Administrateur.";
            return RedirectToAction(nameof(Profil));
        }

        var hasOffres = await _context.OffresEmploi.AnyAsync(o => o.RecruteurId == user.Id);
        var hasCandidatures = await _context.Candidatures.AnyAsync(c => c.CandidatId == user.Id);
        if (hasOffres || hasCandidatures)
        {
            TempData["Error"] = "Le compte est lié à des offres ou candidatures conservées. Contactez un administrateur avant l'effacement.";
            return RedirectToAction(nameof(Profil));
        }

        IdentityResult deleteResult;
        try
        {
            deleteResult = await _userManager.DeleteAsync(user);
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "La suppression est bloquée car des données sont encore liées au compte.";
            return RedirectToAction(nameof(Profil));
        }
        if (!deleteResult.Succeeded)
        {
            TempData["Error"] = string.Join(" ", deleteResult.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Profil));
        }

        await _signInManager.SignOutAsync();
        TempData["Info"] = "Votre compte et vos données ont été supprimés (RGPD).";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["Info"] = "Vous avez été déconnecté.";
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
