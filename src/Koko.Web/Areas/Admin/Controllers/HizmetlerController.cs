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
public class HizmetlerController : Controller
{
    private readonly IHizmetYonetimService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public HizmetlerController(IHizmetYonetimService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        var model = await _service.ListeleAsync(q, page);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _service.GetDetayAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpGet]
    public IActionResult Create() => View(new HizmetFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HizmetFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var result = await _service.OlusturAsync(form);
        if (!result.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, result.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetFormAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HizmetFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var result = await _service.GuncelleAsync(id, form);
        if (!result.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, result.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.GetDetayAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _service.SilVeyaPasifYapAsync(id);
        if (!result.BasariliMi)
        {
            return NotFound();
        }

        if (result.Deger)
        {
            TempData["AdminSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        }
        else
        {
            TempData["AdminInfo"] = _localizer["Admin_DeactivatedInsteadOfDelete"].Value;
        }

        return RedirectToAction(nameof(Index));
    }
}
