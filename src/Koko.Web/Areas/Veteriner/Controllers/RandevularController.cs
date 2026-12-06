using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Veteriner.Controllers;

// Veterinarian's appointment management (strictly scoped to own appointments inside IRandevuService).
[Area("Veteriner")]
[Authorize(Roles = Roles.Veteriner)]
public class RandevularController : Controller
{
    private readonly IRandevuService _randevuService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public RandevularController(IRandevuService randevuService, IStringLocalizer<SharedResource> localizer)
    {
        _randevuService = randevuService;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? tarih, RandevuDurumu? durum)
    {
        var model = new VeterinerRandevularViewModel
        {
            Tarih = tarih,
            Durum = durum,
            Randevular = await _randevuService.ListeleVeterinerRandevulariAsync(tarih, durum)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id, DateOnly? tarih, RandevuDurumu? durum)
    {
        var res = await _randevuService.OnaylaAsync(id);
        if (!res.BasariliMi)
        {
            if (res.Hata is RandevuHata.Bulunamadi) return NotFound();
            TempData["VetError"] = res.Hata!.ToDisplayName(_localizer);
        }
        else
        {
            TempData["VetSuccess"] = _localizer["Vet_ApprovedSuccess"].Value;
        }

        return RedirectToAction(nameof(Index), new { tarih, durum });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id, string redNedeni, DateOnly? tarih, RandevuDurumu? durum)
    {
        var res = await _randevuService.ReddetAsync(id, redNedeni);
        if (!res.BasariliMi)
        {
            if (res.Hata is RandevuHata.Bulunamadi) return NotFound();
            TempData["VetError"] = res.Hata!.ToDisplayName(_localizer);
        }
        else
        {
            TempData["VetSuccess"] = _localizer["Vet_RejectedSuccess"].Value;
        }

        return RedirectToAction(nameof(Index), new { tarih, durum });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(int id, DateOnly? tarih, RandevuDurumu? durum)
    {
        var res = await _randevuService.TamamlaAsync(id);
        if (!res.BasariliMi)
        {
            if (res.Hata is RandevuHata.Bulunamadi) return NotFound();
            TempData["VetError"] = res.Hata!.ToDisplayName(_localizer);
        }
        else
        {
            TempData["VetSuccess"] = _localizer["Vet_CompletedSuccess"].Value;
        }

        return RedirectToAction(nameof(Index), new { tarih, durum });
    }

    [HttpGet]
    public async Task<IActionResult> HastaGecmisi(int hayvanId)
    {
        var model = await _randevuService.GetHastaGecmisiAsync(hayvanId);
        return model == null ? NotFound() : View(model);
    }
}
