using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recrutement.Web.Models;
using Recrutement.Web.Services;

namespace Recrutement.Web.Controllers;

[Authorize(Roles = $"{Roles.Technicien},{Roles.Admin}")]
public class TechnicienController : Controller
{
    private readonly ITechnicienService _technicienService;

    public TechnicienController(ITechnicienService technicienService)
    {
        _technicienService = technicienService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await _technicienService.GetConsoleAsync();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DebloquerCompte(string id)
    {
        var ok = await _technicienService.DebloquerCompteAsync(id, User.Identity?.Name ?? "Technicien", User.IsInRole(Roles.Admin));
        TempData[ok ? "Success" : "Error"] = ok ? "Compte débloqué." : "Compte introuvable ou réservé à un administrateur.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnvoyerLienReinitialisation(string id)
    {
        var (succes, message) = await _technicienService.EnvoyerLienReinitialisationAsync(
            id,
            (email, code) => Url.Action("ReinitialiserMotDePasse", "Account", new { email, code }, Request.Scheme),
            User.Identity?.Name ?? "Technicien");
        TempData[succes ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AjouterCompetence(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom) || nom.Trim().Length > 100)
        {
            TempData["Error"] = "La compétence est obligatoire et doit contenir au maximum 100 caractères.";
            return RedirectToAction(nameof(Index));
        }
        await _technicienService.AjouterCompetenceAsync(nom);
        TempData["Success"] = "Compétence ajoutée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerCompetence(int id)
    {
        await _technicienService.SupprimerCompetenceAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AjouterLieu(string ville)
    {
        if (string.IsNullOrWhiteSpace(ville) || ville.Trim().Length > 120)
        {
            TempData["Error"] = "La ville est obligatoire et doit contenir au maximum 120 caractères.";
            return RedirectToAction(nameof(Index));
        }
        await _technicienService.AjouterLieuAsync(ville);
        TempData["Success"] = "Lieu ajouté.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerLieu(int id)
    {
        var ok = await _technicienService.SupprimerLieuAsync(id);
        TempData[ok ? "Success" : "Error"] = ok
            ? "Lieu supprimé."
            : "Lieu introuvable ou utilisé par une offre.";
        return RedirectToAction(nameof(Index));
    }
}
