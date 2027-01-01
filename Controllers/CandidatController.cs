using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Data;
using Recrutement.Web.Models;
using Recrutement.Web.Services;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Controllers;

[Authorize(Roles = Roles.Candidat)]
public class CandidatController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICandidatureService _candidatureService;
    private readonly IOffreService _offreService;
    private readonly IJoobleApiService _joobleApiService;
    private readonly ApplicationDbContext _context;

    public CandidatController(
        UserManager<ApplicationUser> userManager,
        ICandidatureService candidatureService,
        IOffreService offreService,
        IJoobleApiService joobleApiService,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _candidatureService = candidatureService;
        _offreService = offreService;
        _joobleApiService = joobleApiService;
        _context = context;
    }

    public async Task<IActionResult> Index(string? motsClesJooble, CancellationToken cancellationToken)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var candidatures = await _candidatureService.GetCandidaturesCandidatAsync(user.Id);
        var offres = await _offreService.GetOffresOuvertesAsync(page: 1, pageSize: 4);
        var motsCles = string.IsNullOrWhiteSpace(motsClesJooble) ? "emploi" : motsClesJooble.Trim();
        var offresJooble = await _joobleApiService.RechercherAsync(motsCles, "Maroc", cancellationToken);
        var nouveauxCandidats = await _context.Users
            .AsNoTracking()
            .Where(candidate => candidate.Id != user.Id && candidate.ProfilVisible &&
                _context.UserRoles.Any(userRole => userRole.UserId == candidate.Id &&
                    _context.Roles.Any(role => role.Id == userRole.RoleId && role.Name == Roles.Candidat)))
            .OrderByDescending(candidate => candidate.DateInscription)
            .Take(12)
            .Select(candidate => new CandidatPublicViewModel
            {
                UserId = candidate.Id,
                ProfilVisible = candidate.ProfilVisible,
                Prenom = candidate.Prenom,
                Nom = candidate.Nom,
                AccrocheProfil = candidate.AccrocheProfil,
                DateInscription = candidate.DateInscription
            })
            .ToListAsync(cancellationToken);
        var candidatIds = nouveauxCandidats.Select(candidate => candidate.UserId).ToList();
        var relations = await _context.DemandesConnexion.AsNoTracking()
            .Where(request => (request.ExpediteurId == user.Id && candidatIds.Contains(request.DestinataireId)) ||
                              (request.DestinataireId == user.Id && candidatIds.Contains(request.ExpediteurId)))
            .ToListAsync(cancellationToken);
        foreach (var candidate in nouveauxCandidats)
        {
            var relation = relations.FirstOrDefault(request =>
                request.ExpediteurId == user.Id && request.DestinataireId == candidate.UserId ||
                request.DestinataireId == user.Id && request.ExpediteurId == candidate.UserId);
            candidate.Relation = relation == null ? "Aucune" : relation.Statut == StatutDemandeConnexion.Acceptee ? "Acceptee" :
                relation.Statut == StatutDemandeConnexion.EnAttente ? (relation.ExpediteurId == user.Id ? "Envoyee" : "Recue") : "Aucune";
        }

        var model = new CandidatDashboardViewModel
        {
            Prenom = user.Prenom,
            TotalCandidatures = candidatures.Count,
            CandidaturesEnCours = candidatures.Count(c =>
                c.Statut is StatutCandidature.Recue or StatutCandidature.Preselectionnee or StatutCandidature.Entretien),
            CandidaturesAcceptees = candidatures.Count(c => c.Statut == StatutCandidature.Acceptee),
            CandidaturesRefusees = candidatures.Count(c => c.Statut == StatutCandidature.Refusee),
            CandidaturesRecentes = candidatures.Take(4).ToList(),
            OffresRecentes = offres,
            NouveauxCandidats = nouveauxCandidats,
            MotsClesJooble = motsCles,
            ResultatsJooble = offresJooble
        };

        return View(model);
    }
}
