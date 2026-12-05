using Koko.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

public class HakkimizdaController : Controller
{
    private readonly IKlinikOkumaService _klinikService;

    public HakkimizdaController(IKlinikOkumaService klinikService)
    {
        _klinikService = klinikService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _klinikService.GetHakkimizdaAsync();
        return View(model);
    }
}
