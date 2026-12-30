using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Recrutement.Web.Models;
using Recrutement.Web.Services;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Controllers;

[Authorize]
public class EntretiensController : Controller
{
    private readonly IEntretienService _entretienService;
    private readonly UserManager<ApplicationUser> _userManager;

    public EntretiensController(IEntretienService entretienService, UserManager<ApplicationUser> userManager)
    {
        _entretienService = entretienService;
        _userManager = userManager;
    }

    [Authorize(Roles = Roles.Candidat)]
    public async Task<IActionResult> MesEntretiens()
    {
        var userId = _userManager.GetUserId(User)!;
        var list = await _entretienService.GetEntretiensCandidatAsync(userId);
        return View(list);
    }

    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var list = await _entretienService.GetEntretiensRecruteurAsync(userId);
        return View(list);
    }

    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> Planifier(int candidatureId)
    {
        var recruteurId = _userManager.GetUserId(User)!;
        var model = await _entretienService.GetFormulaireEntretienAsync(candidatureId, recruteurId);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> Planifier(EntretienCreateViewModel model)
    {
        var userId = _userManager.GetUserId(User)!;
        var candidature = await _entretienService.GetFormulaireEntretienAsync(model.CandidatureId, userId);
        if (candidature == null) return NotFound();
        model.CandidatNomComplet = candidature.CandidatNomComplet;
        model.OffreTitre = candidature.OffreTitre;

        if (!Enum.IsDefined(model.Mode))
            ModelState.AddModelError(nameof(model.Mode), "Modalité invalide.");
        if (model.DateHeure <= DateTime.Now)
            ModelState.AddModelError(nameof(model.DateHeure), "La date doit être dans le futur.");
        if (!ModelState.IsValid) return View(model);

        var ok = await _entretienService.PlanifierEntretienAsync(model, userId);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "Impossible de planifier cet entretien. Vérifiez les champs et vos droits sur la candidature.");
            return View(model);
        }
        TempData[ok ? "Success" : "Error"] = ok
            ? "Entretien planifié avec succès."
            : "Impossible de planifier cet entretien.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Recruteur)]
    public async Task<IActionResult> MettreAJour(EntretienUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Statut ou commentaire invalide (2 000 caractères maximum).";
            return RedirectToAction(nameof(Index));
        }
        var userId = _userManager.GetUserId(User)!;
        var ok = await _entretienService.MettreAJourEntretienAsync(model.Id, model.Statut, model.Commentaire ?? "", userId);
        TempData[ok ? "Success" : "Error"] = ok ? "Entretien mis à jour." : "Action refusée.";
        return RedirectToAction(nameof(Index));
    }
}
