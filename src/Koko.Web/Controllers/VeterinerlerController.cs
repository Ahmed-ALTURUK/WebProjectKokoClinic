using Koko.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

public class VeterinerlerController : Controller
{
    private readonly IKlinikOkumaService _klinikService;

    public VeterinerlerController(IKlinikOkumaService klinikService)
    {
        _klinikService = klinikService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _klinikService.GetVeterinerlerAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        var model = await _klinikService.GetVeterinerDetayAsync(id);
        if (model == null)
        {
            return NotFound();
        }
        return View(model);
    }
}
