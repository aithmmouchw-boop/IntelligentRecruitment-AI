using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Recrutement.Web.Models;
using Recrutement.Web.Services;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;
    private readonly IOffreService _offreService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(
        IAdminService adminService,
        IOffreService offreService,
        UserManager<ApplicationUser> userManager)
    {
        _adminService = adminService;
        _offreService = offreService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await _adminService.GetDashboardAsync();
        return View(vm);
    }

    public async Task<IActionResult> Utilisateurs()
    {
        var users = await _adminService.GetUtilisateursAsync();
        return View(users);
    }

    public IActionResult CreerInterne()
    {
        return View(new CreerUtilisateurInterneViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreerInterne(CreerUtilisateurInterneViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (succes, message) = await _adminService.CreerUtilisateurInterneAsync(model);
        if (!succes)
        {
            ModelState.AddModelError(string.Empty, message);
            return View(model);
        }

        TempData["Success"] = message;
        return RedirectToAction(nameof(Utilisateurs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangerRole(string id, string role)
    {
        var adminId = _userManager.GetUserId(User)!;
        var ok = await _adminService.ChangerRoleAsync(id, role, adminId);
        TempData[ok ? "Success" : "Error"] = ok ? "Rôle modifié." : "Modification refusée.";
        return RedirectToAction(nameof(Utilisateurs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BasculerVerrouillage(string id)
    {
        var adminId = _userManager.GetUserId(User)!;
        var ok = await _adminService.BasculerVerrouillageAsync(id, adminId);
        TempData[ok ? "Info" : "Error"] = ok ? "Statut du compte mis à jour." : "Action refusée.";
        return RedirectToAction(nameof(Utilisateurs));
    }

    public async Task<IActionResult> Offres()
    {
        var offres = await _offreService.GetToutesOffresAsync();
        return View(offres);
    }
}
