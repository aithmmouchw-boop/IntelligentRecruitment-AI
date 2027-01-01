using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Recrutement.Web.Models;
using Recrutement.Web.Services;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Controllers;

[Authorize]
public class CandidaturesController : Controller
{
    private readonly ICandidatureService _candidatureService;
    private readonly IOffreService _offreService;
    private readonly IEntretienService _entretienService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CandidaturesController(
        ICandidatureService candidatureService,
        IOffreService offreService,
        IEntretienService entretienService,
        UserManager<ApplicationUser> userManager)
    {
        _candidatureService = candidatureService;
        _offreService = offreService;
        _entretienService = entretienService;
        _userManager = userManager;
    }

    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> TableauDeBordRecruteur()
    {
        var userId = _userManager.GetUserId(User)!;
        var offres = await _offreService.GetOffresParRecruteurAsync(userId);
        var candidatures = await _candidatureService.GetCandidaturesRecruteurAsync(userId);
        var entretiens = await _entretienService.GetEntretiensRecruteurAsync(userId);

        var model = new RecruteurDashboardViewModel
        {
            OffresActives = offres.Count(o => o.EstOuverte),
            OffresPubliees = offres.Count,
            CandidaturesRecues = candidatures.Count,
            CandidaturesAExaminer = candidatures.Count(c => c.Statut == StatutCandidature.Recue),
            EntretiensPlanifies = entretiens.Count(e => e.Statut == StatutEntretien.Planifie && e.DateHeure >= DateTime.Now),
            CandidatsRetenus = candidatures.Count(c => c.Statut == StatutCandidature.Acceptee),
            DernieresCandidatures = candidatures.Take(5).ToList(),
            ProchainsEntretiens = entretiens.Where(e => e.Statut == StatutEntretien.Planifie && e.DateHeure >= DateTime.Now).Take(5).ToList()
        };

        return View(model);
    }

    [Authorize(Roles = Roles.Candidat)]
    public async Task<IActionResult> MesCandidatures()
    {
        var userId = _userManager.GetUserId(User)!;
        var list = await _candidatureService.GetCandidaturesCandidatAsync(userId);
        return View(list);
    }

    [Authorize(Roles = Roles.Candidat)]
    public async Task<IActionResult> Postuler(int offreId)
    {
        var offre = await _offreService.GetOffreByIdAsync(offreId);
        if (offre == null || !offre.AccepteCandidatures) return NotFound();

        return View(new PostulerViewModel
        {
            OffreEmploiId = offre.Id,
            OffreTitre = offre.Titre
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [Authorize(Roles = Roles.Candidat)]
    public async Task<IActionResult> Postuler(PostulerViewModel model)
    {
        var offre = await _offreService.GetOffreByIdAsync(model.OffreEmploiId);
        if (offre == null || !offre.AccepteCandidatures) return NotFound();
        model.OffreTitre = offre.Titre;

        if (model.CvFichier == null)
            ModelState.AddModelError(nameof(model.CvFichier), "Joignez votre CV au format PDF.");
        if (!ModelState.IsValid || model.CvFichier == null)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User)!;
        var (succes, message) = await _candidatureService.PostulerAsync(
            model.OffreEmploiId,
            userId,
            model.LettreMotivation,
            model.CvFichier);

        if (!succes)
        {
            ModelState.AddModelError(string.Empty, message);
            return View(model);
        }

        TempData["Success"] = message;
        return RedirectToAction(nameof(MesCandidatures));
    }

    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> Recruteur()
    {
        var userId = _userManager.GetUserId(User)!;
        var list = await _candidatureService.GetCandidaturesRecruteurAsync(userId);
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> ChangerStatut(int id, StatutCandidature statut)
    {
        if (!Enum.IsDefined(statut))
        {
            TempData["Error"] = "Statut de candidature invalide.";
            return RedirectToAction(nameof(Recruteur));
        }
        var userId = _userManager.GetUserId(User)!;
        var ok = await _candidatureService.ChangerStatutAsync(id, statut, userId);
        TempData[ok ? "Success" : "Error"] = ok
            ? "Statut de la candidature mis à jour."
            : "Action non autorisée.";
        return RedirectToAction(nameof(Recruteur));
    }

    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> TelechargerCv(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var fichier = await _candidatureService.TelechargerCvAsync(id, userId);
        if (fichier == null) return NotFound();

        return File(fichier.Value.Contenu, "application/pdf", fichier.Value.NomOriginal);
    }
}
