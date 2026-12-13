using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

using System;

namespace Koko.Web.Controllers;

[Authorize(Roles = Roles.Uye)]
public class HayvanlarimController : Controller
{
    private readonly IEvcilHayvanService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public HayvanlarimController(IEvcilHayvanService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var pets = await _service.ListeleBenimAsync();
        return View(pets);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _service.GetDetayAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpGet]
    public IActionResult Create() => View(new EvcilHayvanFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EvcilHayvanFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var res = await _service.OlusturAsync(form);
        if (!res.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["MemberSuccess"] = _localizer["Admin_SavedSuccess"].Value;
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
    public async Task<IActionResult> Edit(int id, EvcilHayvanFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var res = await _service.GuncelleAsync(id, form);
        if (!res.BasariliMi)
        {
            if (res.Hata is EvcilHayvanHata.Bulunamadi) return NotFound();
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["MemberSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.GetKartAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var res = await _service.SilAsync(id);
        if (!res.BasariliMi)
        {
            if (res.Hata is EvcilHayvanHata.Bulunamadi) return NotFound();
            TempData["MemberError"] = res.Hata!.ToDisplayName(_localizer);
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["MemberSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }
}
