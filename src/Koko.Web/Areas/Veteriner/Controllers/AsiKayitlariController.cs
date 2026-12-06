using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Veteriner.Controllers;

// Veterinarians manage vaccine records only for pets that have appointments with them.
// Ownership and authorization checks live in IAsiKaydiService.
[Area("Veteriner")]
[Authorize(Roles = Roles.Veteriner)]
public class AsiKayitlariController : Controller
{
    private readonly IAsiKaydiService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public AsiKayitlariController(IAsiKaydiService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? hayvanId, string? q, int page = 1)
    {
        var model = await _service.ListeleYonetimAsync(hayvanId, q, page);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? hayvanId)
    {
        var model = await _service.GetCreateFormAsync(hayvanId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AsiKaydiFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await _service.PopulateSeceneklerAsync(form);
            return View(form);
        }

        var res = await _service.OlusturAsync(form);
        if (!res.BasariliMi)
        {
            if (res.Hata is AsiHata.Bulunamadi) return NotFound();
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            await _service.PopulateSeceneklerAsync(form);
            return View(form);
        }

        TempData["VetSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetEditFormAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AsiKaydiFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await _service.PopulateSeceneklerAsync(form);
            return View(form);
        }

        var res = await _service.GuncelleAsync(id, form);
        if (!res.BasariliMi)
        {
            if (res.Hata is AsiHata.Bulunamadi) return NotFound();
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            await _service.PopulateSeceneklerAsync(form);
            return View(form);
        }

        TempData["VetSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.GetYonetimDetayAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var res = await _service.SilAsync(id);
        if (!res.BasariliMi) return NotFound();

        TempData["VetSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }
}
