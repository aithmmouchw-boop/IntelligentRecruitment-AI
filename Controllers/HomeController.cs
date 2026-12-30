using Microsoft.AspNetCore.Mvc;
using Recrutement.Web.Services;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Controllers;

public class HomeController : Controller
{
    private readonly IOffreService _offreService;

    public HomeController(IOffreService offreService)
    {
        _offreService = offreService;
    }

    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Offres");
        }

        var offres = await _offreService.GetOffresOuvertesAsync(pageSize: 100);
        var vm = new PortailAccueilViewModel
        {
            OffresOuvertes = offres,
            TotalPostes = offres.Sum(o => o.NombrePostes),
            NombreLieux = offres.Select(o => o.Lieu).Distinct().Count()
        };

        return View(vm);
    }

    public IActionResult Error404() => View();

    public IActionResult Error500() => View();

    public IActionResult ErrorStatus(int code)
    {
        return code switch
        {
            404 => View("Error404"),
            403 => RedirectToAction("AccessDenied", "Account"),
            _ => View("Error500")
        };
    }
}
