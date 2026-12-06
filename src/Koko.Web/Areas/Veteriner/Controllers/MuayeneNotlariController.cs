using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Veteriner.Controllers;

// Veterinarian creates/edits MuayeneNotu ONLY for their own Tamamlandi appointments.
[Area("Veteriner")]
[Authorize(Roles = Roles.Veteriner)]
public class MuayeneNotlariController : Controller
{
    private readonly IMuayeneNotuService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public MuayeneNotlariController(IMuayeneNotuService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int randevuId)
    {
        var res = await _service.GetFormForRandevuAsync(randevuId);
        if (!res.BasariliMi)
        {
            if (res.Hata is MuayeneNotuHata.Bulunamadi) return NotFound();
            TempData["VetError"] = res.Hata!.ToDisplayName(_localizer);
            return RedirectToAction("Index", "Randevular");
        }

        return View(res.Deger);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(MuayeneNotuFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var res = await _service.KaydetAsync(form);
        if (!res.BasariliMi)
        {
            if (res.Hata is MuayeneNotuHata.Bulunamadi) return NotFound();
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["VetSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction("Index", "Randevular");
    }
}
