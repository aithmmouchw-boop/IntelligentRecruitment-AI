using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Recrutement.Web.Models;
using Recrutement.Web.Services;

namespace Recrutement.Web.Controllers;

[Authorize(Roles = $"{Roles.Technicien},{Roles.Admin}")]
public class TechnicienController : Controller
{
    private readonly ITechnicienService _technicienService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;

    public TechnicienController(ITechnicienService technicienService, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment)
    {
        _technicienService = technicienService;
        _userManager = userManager;
        _environment = environment;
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
    public async Task<IActionResult> GenererLienLocal(string id)
    {
        if (!_environment.IsDevelopment()) return NotFound();

        var user = await _userManager.FindByIdAsync(id);
        if (user?.Email == null)
        {
            TempData["Error"] = "Utilisateur introuvable.";
            return RedirectToAction(nameof(Index));
        }

        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
        var lien = Url.Action("ReinitialiserMotDePasse", "Account", new { email = user.Email, code }, Request.Scheme);
        if (string.IsNullOrWhiteSpace(lien))
        {
            TempData["Error"] = "Impossible de créer le lien local.";
            return RedirectToAction(nameof(Index));
        }

        return Redirect(lien);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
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
    public async Task<IActionResult> SupprimerCompetence(int id, string motif)
    {
        if (string.IsNullOrWhiteSpace(motif) || motif.Trim().Length > 500)
        {
            TempData["Error"] = "Indiquez le problème constaté (500 caractères maximum) avant la suppression.";
            return RedirectToAction(nameof(Index), new { section = "references" });
        }

        var ok = await _technicienService.SupprimerCompetenceAsync(id, motif, User.Identity?.Name ?? "Technicien");
        TempData[ok ? "Success" : "Error"] = ok ? "Compétence supprimée et motif ajouté aux journaux." : "Compétence introuvable.";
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
