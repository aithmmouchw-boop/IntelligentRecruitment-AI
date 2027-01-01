using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Data;
using Recrutement.Web.Models;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Controllers;

[Authorize(Roles = Roles.Candidat)]
public class NetworkController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public NetworkController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? recherche, CancellationToken cancellationToken)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();

        var roleCandidateIds = (await _userManager.GetUsersInRoleAsync(Roles.Candidat))
            .Where(user => user.Id != current.Id)
            .Select(user => user.Id)
            .ToList();
        var hasSearch = !string.IsNullOrWhiteSpace(recherche);
        var query = _context.Users.AsNoTracking().Where(user => roleCandidateIds.Contains(user.Id) && (user.ProfilVisible || hasSearch));
        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var searchTerms = recherche.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var term in searchTerms)
            {
                query = query.Where(user => user.Prenom.Contains(term) || user.Nom.Contains(term) || user.AccrocheProfil.Contains(term));
            }
        }

        var candidates = await query.OrderByDescending(user => user.DateInscription).Take(40)
            .Select(user => new CandidatPublicViewModel
            {
                UserId = user.Id,
                ProfilVisible = user.ProfilVisible,
                Prenom = user.Prenom,
                Nom = user.Nom,
                AccrocheProfil = user.AccrocheProfil,
                DateInscription = user.DateInscription
            }).ToListAsync(cancellationToken);

        var candidateIds = candidates.Select(candidate => candidate.UserId).ToList();
        var relations = await _context.DemandesConnexion.AsNoTracking()
            .Where(request => (request.ExpediteurId == current.Id && candidateIds.Contains(request.DestinataireId)) ||
                              (request.DestinataireId == current.Id && candidateIds.Contains(request.ExpediteurId)))
            .ToListAsync(cancellationToken);
        foreach (var candidate in candidates)
        {
            var relation = relations.FirstOrDefault(request => request.ExpediteurId == current.Id && request.DestinataireId == candidate.UserId ||
                                                                request.DestinataireId == current.Id && request.ExpediteurId == candidate.UserId);
            candidate.Relation = relation == null ? "Aucune" : relation.Statut == StatutDemandeConnexion.Acceptee ? "Acceptee" :
                relation.Statut == StatutDemandeConnexion.EnAttente ? (relation.ExpediteurId == current.Id ? "Envoyee" : "Recue") : "Aucune";
        }

        var incoming = await _context.DemandesConnexion.AsNoTracking()
            .Where(request => request.DestinataireId == current.Id && request.Statut == StatutDemandeConnexion.EnAttente)
            .Include(request => request.Expediteur)
            .OrderByDescending(request => request.DateDemande)
            .Select(request => new DemandeConnexionItemViewModel
            {
                Id = request.Id,
                UserId = request.ExpediteurId,
                NomComplet = request.Expediteur!.Prenom + " " + request.Expediteur.Nom,
                Accroche = request.Expediteur.AccrocheProfil,
                Date = request.DateDemande
            }).ToListAsync(cancellationToken);

        var accepted = relations.Where(request => request.Statut == StatutDemandeConnexion.Acceptee).ToList();
        var connectedIds = accepted.Select(request => request.ExpediteurId == current.Id ? request.DestinataireId : request.ExpediteurId).Distinct().ToList();
        var connectedUsers = await _context.Users.AsNoTracking().Where(user => connectedIds.Contains(user.Id))
            .Select(user => new DemandeConnexionItemViewModel
            {
                UserId = user.Id,
                NomComplet = user.Prenom + " " + user.Nom,
                Accroche = user.AccrocheProfil
            }).ToListAsync(cancellationToken);

        return View(new NetworkIndexViewModel { Recherche = recherche, Candidats = candidates, DemandesRecues = incoming, Connexions = connectedUsers });
    }

    public async Task<IActionResult> Profil(string userId, CancellationToken cancellationToken)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();
        if (userId == current.Id) return RedirectToAction("Profil", "Account");
        var candidate = await _userManager.FindByIdAsync(userId);
        if (candidate == null || !candidate.ProfilVisible || !await _userManager.IsInRoleAsync(candidate, Roles.Candidat)) return NotFound();

        var relation = await _context.DemandesConnexion.AsNoTracking().FirstOrDefaultAsync(request =>
            (request.ExpediteurId == current.Id && request.DestinataireId == candidate.Id) ||
            (request.ExpediteurId == candidate.Id && request.DestinataireId == current.Id), cancellationToken);
        var model = new ProfilPublicCandidatViewModel
        {
            UserId = candidate.Id,
            Prenom = candidate.Prenom,
            Nom = candidate.Nom,
            AccrocheProfil = candidate.AccrocheProfil,
            Relation = relation == null || relation.Statut == StatutDemandeConnexion.Refusee ? "Aucune" :
                relation.Statut == StatutDemandeConnexion.Acceptee ? "Acceptee" :
                relation.ExpediteurId == current.Id ? "Envoyee" : "Recue",
            PartageContenu = candidate.ContenuProfilVisible,
            NombreConnexions = await _context.DemandesConnexion.CountAsync(request => request.Statut == StatutDemandeConnexion.Acceptee &&
                (request.ExpediteurId == candidate.Id || request.DestinataireId == candidate.Id), cancellationToken)
        };

        if (model.PartageContenu)
        {
            model.Publications = await _context.PublicationsCandidats.AsNoTracking().Where(post => post.CandidatId == candidate.Id)
                .OrderByDescending(post => post.DatePublication).ToListAsync(cancellationToken);
            model.Competences = await _context.CompetencesProfil.AsNoTracking().Where(skill => skill.CandidatId == candidate.Id)
                .OrderBy(skill => skill.Nom).ToListAsync(cancellationToken);
            model.Experiences = await _context.ExperiencesProfessionnelles.AsNoTracking().Where(experience => experience.CandidatId == candidate.Id)
                .OrderByDescending(experience => experience.PosteActuel).ThenByDescending(experience => experience.DateDebut).ToListAsync(cancellationToken);
            model.Formations = await _context.FormationsCandidats.AsNoTracking().Where(education => education.CandidatId == candidate.Id)
                .OrderByDescending(education => education.DateDebut).ToListAsync(cancellationToken);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Connect(string userId)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();
        if (string.IsNullOrWhiteSpace(userId) || userId == current.Id) return BadRequest();

        var target = await _userManager.FindByIdAsync(userId);
        if (target == null || !target.ProfilVisible || !await _userManager.IsInRoleAsync(target, Roles.Candidat)) return NotFound();

        var request = await _context.DemandesConnexion.FirstOrDefaultAsync(item =>
            (item.ExpediteurId == current.Id && item.DestinataireId == target.Id) ||
            (item.ExpediteurId == target.Id && item.DestinataireId == current.Id));
        if (request == null)
        {
            request = new DemandeConnexion { ExpediteurId = current.Id, DestinataireId = target.Id };
            _context.DemandesConnexion.Add(request);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Votre demande de connexion a été envoyée.";
        }
        else if (request.Statut == StatutDemandeConnexion.Refusee)
        {
            request.ExpediteurId = current.Id;
            request.DestinataireId = target.Id;
            request.Statut = StatutDemandeConnexion.EnAttente;
            request.DateDemande = DateTime.UtcNow;
            request.DateReponse = null;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Votre nouvelle demande de connexion a été envoyée.";
        }
        else
        {
            TempData["Info"] = request.Statut == StatutDemandeConnexion.Acceptee
                ? "Vous êtes déjà en relation avec ce candidat."
                : "Une demande de connexion existe déjà entre vos deux comptes.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Repondre(int id, bool accepter)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();
        var request = await _context.DemandesConnexion.FirstOrDefaultAsync(item => item.Id == id && item.DestinataireId == current.Id);
        if (request == null || request.Statut != StatutDemandeConnexion.EnAttente) return NotFound();

        request.Statut = accepter ? StatutDemandeConnexion.Acceptee : StatutDemandeConnexion.Refusee;
        request.DateReponse = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        TempData["Success"] = accepter ? "Demande acceptée. Vous pouvez maintenant vous écrire." : "Demande refusée.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Messages(CancellationToken cancellationToken)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();
        var connectedIds = await GetConnectedIdsAsync(current.Id, cancellationToken);
        var messages = await _context.MessagesPrives.AsNoTracking()
            .Where(message => (message.ExpediteurId == current.Id && connectedIds.Contains(message.DestinataireId)) ||
                              (message.DestinataireId == current.Id && connectedIds.Contains(message.ExpediteurId)))
            .OrderByDescending(message => message.DateEnvoi)
            .Include(message => message.Expediteur)
            .Include(message => message.Destinataire)
            .ToListAsync(cancellationToken);

        var conversations = messages.GroupBy(message => message.ExpediteurId == current.Id ? message.DestinataireId : message.ExpediteurId)
            .Select(group =>
            {
                var last = group.First();
                var other = last.ExpediteurId == current.Id ? last.Destinataire : last.Expediteur;
                return new ConversationItemViewModel
                {
                    UserId = group.Key,
                    NomComplet = other == null ? "Candidat" : $"{other.Prenom} {other.Nom}",
                    DernierMessage = last.Contenu,
                    DateDernierMessage = last.DateEnvoi,
                    NonLus = group.Count(message => message.DestinataireId == current.Id && !message.EstLu)
                };
            }).OrderByDescending(item => item.DateDernierMessage).ToList();

        return View(new MessagesViewModel { Conversations = conversations });
    }

    public async Task<IActionResult> Conversation(string userId, CancellationToken cancellationToken)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();
        if (!await IsConnectedAsync(current.Id, userId, cancellationToken)) return Forbid();
        var other = await _userManager.FindByIdAsync(userId);
        if (other == null || !await _userManager.IsInRoleAsync(other, Roles.Candidat)) return NotFound();

        var unread = await _context.MessagesPrives.Where(message => message.ExpediteurId == userId && message.DestinataireId == current.Id && !message.EstLu)
            .ToListAsync(cancellationToken);
        if (unread.Count > 0)
        {
            unread.ForEach(message => message.EstLu = true);
            await _context.SaveChangesAsync(cancellationToken);
        }

        var messages = await _context.MessagesPrives.AsNoTracking()
            .Where(message => (message.ExpediteurId == current.Id && message.DestinataireId == userId) ||
                              (message.ExpediteurId == userId && message.DestinataireId == current.Id))
            .OrderBy(message => message.DateEnvoi)
            .Select(message => new MessageItemViewModel
            {
                ExpediteurId = message.ExpediteurId,
                Contenu = message.Contenu,
                DateEnvoi = message.DateEnvoi,
                EstLu = message.EstLu
            }).ToListAsync(cancellationToken);

        return View(new ConversationViewModel { UserId = userId, NomComplet = $"{other.Prenom} {other.Nom}", Messages = messages });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnvoyerMessage(ConversationViewModel model)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();
        if (!await IsConnectedAsync(current.Id, model.UserId, CancellationToken.None)) return Forbid();
        var other = await _userManager.FindByIdAsync(model.UserId);
        if (other == null) return NotFound();
        if (string.IsNullOrWhiteSpace(model.NouveauMessage) || model.NouveauMessage.Length > 2000)
        {
            TempData["Error"] = "Le message doit contenir entre 1 et 2000 caractères.";
            return RedirectToAction(nameof(Conversation), new { userId = model.UserId });
        }

        _context.MessagesPrives.Add(new MessagePrive
        {
            ExpediteurId = current.Id,
            DestinataireId = other.Id,
            Contenu = model.NouveauMessage.Trim(),
            DateEnvoi = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Conversation), new { userId = other.Id });
    }

    public async Task<IActionResult> Notifications(CancellationToken cancellationToken)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();
        var requests = await _context.DemandesConnexion.AsNoTracking()
            .Where(request => request.DestinataireId == current.Id && request.Statut == StatutDemandeConnexion.EnAttente)
            .Include(request => request.Expediteur)
            .OrderByDescending(request => request.DateDemande)
            .Select(request => new DemandeConnexionItemViewModel
            {
                Id = request.Id,
                UserId = request.ExpediteurId,
                NomComplet = request.Expediteur!.Prenom + " " + request.Expediteur.Nom,
                Accroche = request.Expediteur.AccrocheProfil,
                Date = request.DateDemande
            }).ToListAsync(cancellationToken);
        var unreadMessages = await _context.MessagesPrives.AsNoTracking()
            .Where(message => message.DestinataireId == current.Id && !message.EstLu)
            .Include(message => message.Expediteur)
            .OrderByDescending(message => message.DateEnvoi)
            .ToListAsync(cancellationToken);
        var unread = unreadMessages.GroupBy(message => message.ExpediteurId).Select(group => group.First()).Select(message => new ConversationItemViewModel
        {
            UserId = message.ExpediteurId,
            NomComplet = message.Expediteur == null ? "Candidat" : $"{message.Expediteur.Prenom} {message.Expediteur.Nom}",
            DernierMessage = message.Contenu,
            DateDernierMessage = message.DateEnvoi,
            NonLus = unreadMessages.Count(item => item.ExpediteurId == message.ExpediteurId)
        }).ToList();

        var publicationNotifications = await _context.NotificationsCandidats.AsNoTracking()
            .Where(notification => notification.DestinataireId == current.Id)
            .Include(notification => notification.Acteur)
            .Include(notification => notification.Publication)
            .OrderByDescending(notification => notification.DateCreation)
            .Take(50)
            .Select(notification => new NotificationFeedItemViewModel
            {
                ActeurId = notification.ActeurId,
                NomActeur = notification.Acteur!.Prenom + " " + notification.Acteur.Nom,
                Titre = "Nouvelle publication",
                Texte = notification.Publication!.Contenu,
                Lien = "/Network/Profil/" + notification.ActeurId,
                Date = notification.DateCreation
            }).ToListAsync(cancellationToken);

        var cutoff = DateTime.UtcNow.AddDays(-14);
        var recentOffers = await _context.OffresEmploi.AsNoTracking()
            .Where(offer => offer.EstOuverte && offer.DateCreation >= cutoff)
            .Include(offer => offer.Recruteur)
            .OrderByDescending(offer => offer.DateCreation)
            .Take(20)
            .Select(offer => new NotificationFeedItemViewModel
            {
                Titre = offer.Titre,
                NomActeur = offer.Recruteur == null ? "Entreprise" : offer.Recruteur.Nom,
                Texte = offer.Lieu,
                Lien = "/Offres/Details/" + offer.Id,
                Date = offer.DateCreation
            }).ToListAsync(cancellationToken);

        var offersSinceLastCheck = await _context.OffresEmploi.AsNoTracking()
            .CountAsync(offer => offer.EstOuverte && offer.DateCreation > (current.DerniereConsultationNotifications ?? current.DateInscription), cancellationToken);
        var unreadCount = requests.Count + await _context.NotificationsCandidats.CountAsync(notification => notification.DestinataireId == current.Id && !notification.EstLue, cancellationToken)
            + offersSinceLastCheck;

        current.DerniereConsultationNotifications = DateTime.UtcNow;
        var postNotifications = await _context.NotificationsCandidats
            .Where(notification => notification.DestinataireId == current.Id && !notification.EstLue)
            .ToListAsync(cancellationToken);
        postNotifications.ForEach(notification => notification.EstLue = true);
        await _userManager.UpdateAsync(current);

        return View(new NotificationsViewModel
        {
            DemandesRecues = requests,
            MessagesNonLus = unread,
            PublicationsConnexions = publicationNotifications,
            OffresRecentes = recentOffers,
            NonLus = unreadCount
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarquerNotificationsLues(CancellationToken cancellationToken)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current == null) return Challenge();

        var notifications = await _context.NotificationsCandidats
            .Where(notification => notification.DestinataireId == current.Id && !notification.EstLue)
            .ToListAsync(cancellationToken);
        foreach (var notification in notifications) notification.EstLue = true;
        await _context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Notifications));
    }

    private async Task<List<string>> GetConnectedIdsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _context.DemandesConnexion.AsNoTracking()
            .Where(request => request.Statut == StatutDemandeConnexion.Acceptee && (request.ExpediteurId == userId || request.DestinataireId == userId))
            .Select(request => request.ExpediteurId == userId ? request.DestinataireId : request.ExpediteurId)
            .ToListAsync(cancellationToken);
    }

    private Task<bool> IsConnectedAsync(string firstId, string secondId, CancellationToken cancellationToken)
    {
        return _context.DemandesConnexion.AnyAsync(request => request.Statut == StatutDemandeConnexion.Acceptee &&
            ((request.ExpediteurId == firstId && request.DestinataireId == secondId) ||
             (request.ExpediteurId == secondId && request.DestinataireId == firstId)), cancellationToken);
    }
}
