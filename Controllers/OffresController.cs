using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Recrutement.Web.Models;
using Recrutement.Web.Services;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Controllers;

public class OffresController : Controller
{
    private readonly IOffreService _offreService;
    private readonly UserManager<ApplicationUser> _userManager;
    private const int TaillePage = 10;

    public OffresController(IOffreService offreService, UserManager<ApplicationUser> userManager)
    {
        _offreService = offreService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? motCle, TypeContrat? contrat, string? lieu, int page = 1)
    {
        if (contrat.HasValue && !Enum.IsDefined(contrat.Value))
            contrat = null;
        var total = await _offreService.CountOffresOuvertesAsync(motCle, contrat, lieu);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)TaillePage));
        page = Math.Clamp(page, 1, totalPages);
        var offres = await _offreService.GetOffresOuvertesAsync(motCle, contrat, lieu, page, TaillePage);

        ViewData["MotCle"] = motCle;
        ViewData["Contrat"] = contrat;
        ViewData["Lieu"] = lieu;
        ViewData["LieuxReference"] = await _offreService.GetLieuxReferenceAsync();
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        return View(offres);
    }

    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> MesOffres()
    {
        var userId = _userManager.GetUserId(User)!;
        var offres = await _offreService.GetOffresParRecruteurAsync(userId);
        return View(offres);
    }

    public async Task<IActionResult> Details(int id)
    {
        var offre = await _offreService.GetOffreByIdAsync(id);
        if (offre == null) return NotFound();
        return View(offre);
    }

    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> Create()
    {
        return View(await ChargerReferentielsAsync(new OffreCreateViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> Create(OffreCreateViewModel model)
    {
        await ValiderOffreAsync(model);
        if (!ModelState.IsValid) return View(await ChargerReferentielsAsync(model));

        var userId = _userManager.GetUserId(User)!;
        await _offreService.CreerOffreAsync(model, userId);
        TempData["Success"] = $"L'offre « {model.Titre} » a été publiée.";
        return User.IsInRole(Roles.Recruteur)
            ? RedirectToAction(nameof(MesOffres))
            : RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = $"{Roles.Recruteur},{Roles.Admin}")]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var vm = await _offreService.GetOffreForEditAsync(id, userId, User.IsInRole(Roles.Admin));
        if (vm == null) return Forbid();
        ViewData["OffreId"] = id;
        return View(await ChargerReferentielsAsync(vm));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{Roles.Recruteur},{Roles.Admin}")]
    public async Task<IActionResult> Edit(int id, OffreCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["OffreId"] = id;
            return View(await ChargerReferentielsAsync(model));
        }

        await ValiderOffreAsync(model);
        if (!ModelState.IsValid)
        {
            ViewData["OffreId"] = id;
            return View(await ChargerReferentielsAsync(model));
        }

        var userId = _userManager.GetUserId(User)!;
        var ok = await _offreService.ModifierOffreAsync(id, model, userId, User.IsInRole(Roles.Admin));
        if (!ok) return Forbid();

        TempData["Success"] = "Offre modifiée avec succès.";
        return User.IsInRole(Roles.Recruteur)
            ? RedirectToAction(nameof(MesOffres))
            : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{Roles.Recruteur},{Roles.Admin}")]
    public async Task<IActionResult> BasculerStatut(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var ok = await _offreService.BasculerStatutOffreAsync(id, userId, User.IsInRole(Roles.Admin));
        TempData[ok ? "Success" : "Error"] = ok ? "Statut de l'offre mis à jour." : "Action refusée ou offre introuvable.";
        return User.IsInRole(Roles.Recruteur)
            ? RedirectToAction(nameof(MesOffres))
            : RedirectToAction("Offres", "Admin");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{Roles.Recruteur},{Roles.Admin}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var ok = await _offreService.SupprimerOffreAsync(id, userId, User.IsInRole(Roles.Admin));
        TempData[ok ? "Success" : "Error"] = ok ? "Offre supprimée." : "Suppression refusée.";
        return User.IsInRole(Roles.Recruteur)
            ? RedirectToAction(nameof(MesOffres))
            : RedirectToAction("Offres", "Admin");
    }

    private async Task ValiderOffreAsync(OffreCreateViewModel model)
    {
        if (model.NouvellesCompetences.Count > 20 || model.NouvellesCompetences.Any(c => string.IsNullOrWhiteSpace(c) || c.Trim().Length > 100))
            ModelState.AddModelError(nameof(model.NouvellesCompetences), "Chaque compétence personnalisée doit contenir entre 1 et 100 caractères (20 maximum).");
        if (!Enum.IsDefined(model.TypeContrat))
            ModelState.AddModelError(nameof(model.TypeContrat), "Type de contrat invalide.");
        if (model.DateLimite.Date <= DateTime.Today)
            ModelState.AddModelError(nameof(model.DateLimite), "La date limite doit être dans le futur.");
        if (!await _offreService.ReferencesValidesAsync(model.LieuReferenceId, model.CompetenceIds))
            ModelState.AddModelError(nameof(model.LieuReferenceId), "Choisissez une ville et des compétences existantes.");
    }

    private async Task<OffreCreateViewModel> ChargerReferentielsAsync(OffreCreateViewModel model)
    {
        model.LieuxDisponibles = (await _offreService.GetLieuxReferenceAsync())
            .Select(l => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(l.Ville, l.Id.ToString(), l.Id == model.LieuReferenceId))
            .ToList();
        model.CompetencesDisponibles = (await _offreService.GetCompetencesAsync())
            .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(c.Nom, c.Id.ToString(), model.CompetenceIds.Contains(c.Id)))
            .ToList();
        return model;
    }
}
