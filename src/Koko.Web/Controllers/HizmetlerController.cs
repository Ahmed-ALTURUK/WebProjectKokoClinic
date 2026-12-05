using Koko.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

public class HizmetlerController : Controller
{
    private readonly IKlinikOkumaService _klinikService;

    public HizmetlerController(IKlinikOkumaService klinikService)
    {
        _klinikService = klinikService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q)
    {
        var model = await _klinikService.GetHizmetlerAsync(q);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        var model = await _klinikService.GetHizmetDetayAsync(id);
        if (model == null)
        {
            return NotFound();
        }
        return View(model);
    }
}
