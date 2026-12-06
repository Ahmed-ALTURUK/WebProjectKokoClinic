using Koko.Web.Models;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class IletisimMesajlariController : Controller
{
    private readonly IIcerikYonetimService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public IletisimMesajlariController(IIcerikYonetimService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1) => View(await _service.MesajListeleAsync(q, page));

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _service.MesajGetirVeOkunduIsaretleAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.MesajGetirAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var res = await _service.MesajSilAsync(id);
        if (!res.BasariliMi) return NotFound();

        TempData["AdminSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }
}
