using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebcastFeatureToggleDemo.Models;

namespace WebcastFeatureToggleDemo.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public async Task<IActionResult> Index([FromServices] Microsoft.FeatureManagement.IFeatureManager featureManager)
    {
        ViewBag.WelcomeMessage = await featureManager.IsEnabledAsync("WelcomeMessage");
        ViewBag.ExtraButton = await featureManager.IsEnabledAsync("ExtraButton");
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
