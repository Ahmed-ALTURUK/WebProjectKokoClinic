using Koko.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

public class GaleriController : Controller
{
    private readonly IKlinikOkumaService _klinikService;

    public GaleriController(IKlinikOkumaService klinikService)
    {
        _klinikService = klinikService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _klinikService.GetGaleriAsync();
        return View(model);
    }
}
