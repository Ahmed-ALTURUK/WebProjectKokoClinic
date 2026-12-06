using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Services;
using Koko.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class MusteriYorumlariController : Controller
{
    private readonly IIcerikYonetimService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public MusteriYorumlariController(IIcerikYonetimService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1) => View(await _service.YorumListeleAsync(q, page));

    [HttpGet]
    public IActionResult Create() => View(new MusteriYorumuFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MusteriYorumuFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var res = await _service.YorumOlusturAsync(form);
        if (!res.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.YorumGetirAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MusteriYorumuFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var res = await _service.YorumGuncelleAsync(id, form);
        if (!res.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.YorumGetirAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var res = await _service.YorumSilAsync(id);
        if (!res.BasariliMi) return NotFound();

        TempData["AdminSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }
}
