using System.Diagnostics;
using Koko.Web.Models;
using Koko.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

public class HomeController : Controller
{
    private readonly IKlinikOkumaService _klinikService;

    public HomeController(IKlinikOkumaService klinikService)
    {
        _klinikService = klinikService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _klinikService.GetHomeAsync();
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult StatusCodePage(int code)
    {
        if (code == StatusCodes.Status404NotFound)
        {
            return View("NotFound");
        }

        return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
