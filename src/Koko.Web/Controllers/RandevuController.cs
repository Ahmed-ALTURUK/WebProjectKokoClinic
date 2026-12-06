using System.Globalization;
using Koko.Web.Dtos;
using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Controllers;

// Member booking flow ("Randevu Al") and "Randevularım".
// All slot calculations, ownership checks, and conflict rules live in IRandevuService.
[Authorize(Roles = Roles.Uye)]
public class RandevuController : Controller
{
    private readonly IRandevuService _randevuService;
    private readonly IEvcilHayvanService _hayvanService;
    private readonly IKlinikOkumaService _klinikService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public RandevuController(
        IRandevuService randevuService,
        IEvcilHayvanService hayvanService,
        IKlinikOkumaService klinikService,
        IStringLocalizer<SharedResource> localizer)
    {
        _randevuService = randevuService;
        _hayvanService = hayvanService;
        _klinikService = klinikService;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Al(int? hizmetId, DateOnly? tarih)
    {
        var model = new RandevuAlFormViewModel
        {
            Tarih = tarih ?? DateOnly.FromDateTime(DateTime.Today.AddDays(1))
        };

        await DoldurSeceneklerAsync(model);

        if (hizmetId.HasValue && model.Hizmetler.Any(h => h.Id == hizmetId.Value))
        {
            model.HizmetId = hizmetId.Value;
        }
        else if (model.Hizmetler.Count > 0)
        {
            model.HizmetId = model.Hizmetler[0].Id;
        }

        if (model.Hayvanlar.Count > 0)
        {
            model.EvcilHayvanId = model.Hayvanlar[0].Id;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Al(RandevuAlFormViewModel form)
    {
        if (!TimeOnly.TryParseExact(form.Saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var saat))
        {
            ModelState.AddModelError(nameof(form.Saat), _localizer["Validation_Required"].Value);
        }

        if (!ModelState.IsValid)
        {
            await DoldurSeceneklerAsync(form);
            return View(form);
        }

        var dto = new RandevuOlusturDto
        {
            EvcilHayvanId = form.EvcilHayvanId,
            HizmetId = form.HizmetId,
            VeterinerId = form.VeterinerId,
            Baslangic = form.Tarih.ToDateTime(saat),
            SahipNotu = form.SahipNotu
        };

        var res = await _randevuService.OlusturAsync(dto);
        if (!res.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            await DoldurSeceneklerAsync(form);
            return View(form);
        }

        TempData["RandevuSuccess"] = _localizer["Booking_CreatedSuccess"].Value;
        return RedirectToAction(nameof(Randevularim));
    }

    // Internal AJAX endpoint used by booking & edit pages; delegates directly to IRandevuService.
    [HttpGet]
    public async Task<IActionResult> UygunSaatler(int hizmetId, DateOnly tarih, int? haricRandevuId = null)
    {
        var hekimler = await _randevuService.GetUygunSaatlerAsync(hizmetId, tarih, veterinerId: null, haricRandevuId: haricRandevuId);

        var payload = hekimler.Select(h => new
        {
            veterinerId = h.VeterinerId,
            adSoyad = h.AdSoyad,
            unvan = h.Unvan,
            fotografYolu = h.FotografYolu,
            saatler = h.Saatler.Select(s => s.ToString("HH:mm", CultureInfo.InvariantCulture)).ToList()
        });

        return Json(payload);
    }

    [HttpGet]
    public async Task<IActionResult> Randevularim(RandevuDurumu? durum = null)
    {
        var model = new RandevularimViewModel
        {
            SecilenDurum = durum,
            Randevular = await _randevuService.ListeleBenimRandevularimAsync(durum)
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        var detay = await _randevuService.GetBenimRandevuDetayAsync(id);
        return detay == null ? NotFound() : View(detay);
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var detay = await _randevuService.GetBenimRandevuDetayAsync(id);
        if (detay == null)
        {
            return NotFound();
        }

        if (detay.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["RandevuError"] = RandevuHata.SadeceBekliyorDuzenlenebilir.ToDisplayName(_localizer);
            return RedirectToAction(nameof(Randevularim));
        }

        var model = new RandevuAlFormViewModel
        {
            Id = detay.Id,
            EvcilHayvanId = detay.EvcilHayvanId,
            HizmetId = detay.HizmetId,
            Tarih = DateOnly.FromDateTime(detay.Baslangic),
            VeterinerId = detay.VeterinerId,
            Saat = detay.Baslangic.ToString("HH:mm", CultureInfo.InvariantCulture),
            SahipNotu = detay.SahipNotu
        };

        await DoldurSeceneklerAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, RandevuAlFormViewModel form)
    {
        form.Id = id;

        if (!TimeOnly.TryParseExact(form.Saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var saat))
        {
            ModelState.AddModelError(nameof(form.Saat), _localizer["Validation_Required"].Value);
        }

        if (!ModelState.IsValid)
        {
            await DoldurSeceneklerAsync(form);
            return View(form);
        }

        var dto = new RandevuOlusturDto
        {
            EvcilHayvanId = form.EvcilHayvanId,
            HizmetId = form.HizmetId,
            VeterinerId = form.VeterinerId,
            Baslangic = form.Tarih.ToDateTime(saat),
            SahipNotu = form.SahipNotu
        };

        var res = await _randevuService.GuncelleAsync(id, dto);
        if (!res.BasariliMi)
        {
            if (res.Hata is RandevuHata.Bulunamadi) return NotFound();
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            await DoldurSeceneklerAsync(form);
            return View(form);
        }

        TempData["RandevuSuccess"] = _localizer["Booking_UpdatedSuccess"].Value;
        return RedirectToAction(nameof(Randevularim));
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var detay = await _randevuService.GetBenimRandevuDetayAsync(id);
        if (detay == null)
        {
            return NotFound();
        }

        if (detay.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["RandevuError"] = RandevuHata.SadeceBekliyorDuzenlenebilir.ToDisplayName(_localizer);
            return RedirectToAction(nameof(Randevularim));
        }

        return View(detay);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var res = await _randevuService.SilAsync(id);
        if (!res.BasariliMi)
        {
            if (res.Hata is RandevuHata.Bulunamadi) return NotFound();
            TempData["RandevuError"] = res.Hata!.ToDisplayName(_localizer);
            return RedirectToAction(nameof(Randevularim));
        }

        TempData["RandevuSuccess"] = _localizer["Booking_DeletedSuccess"].Value;
        return RedirectToAction(nameof(Randevularim));
    }

    private async Task DoldurSeceneklerAsync(RandevuAlFormViewModel model)
    {
        model.Hayvanlar = await _hayvanService.ListeleBenimAsync();
        model.Hizmetler = (await _klinikService.GetHizmetlerAsync()).Hizmetler;
    }
}
