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
public class MusaitliklerController : Controller
{
    private readonly IVeterinerMusaitlikService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public MusaitliklerController(IVeterinerMusaitlikService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? veterinerId, int page = 1)
    {
        ViewBag.Veterinerler = await _service.GetVeterinerSecenekleriAsync();
        ViewBag.SeciliVeterinerId = veterinerId;
        var model = await _service.ListeleAsync(veterinerId, page);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? veterinerId)
    {
        var model = await _service.GetCreateFormAsync(veterinerId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MusaitlikFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await _service.PopulateVeterinerlerAsync(form);
            return View(form);
        }

        var result = await _service.OlusturAsync(form);
        if (!result.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, result.Hata!.ToDisplayName(_localizer));
            await _service.PopulateVeterinerlerAsync(form);
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index), new { veterinerId = form.VeterinerId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetEditFormAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MusaitlikFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await _service.PopulateVeterinerlerAsync(form);
            return View(form);
        }

        var result = await _service.GuncelleAsync(id, form);
        if (!result.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, result.Hata!.ToDisplayName(_localizer));
            await _service.PopulateVeterinerlerAsync(form);
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index), new { veterinerId = form.VeterinerId });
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
        var result = await _service.SilAsync(id);
        if (!result.BasariliMi) return NotFound();

        TempData["AdminSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }
}
