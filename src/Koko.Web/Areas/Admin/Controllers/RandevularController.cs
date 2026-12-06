using System.Globalization;
using Koko.Web.Dtos;
using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Admin.Controllers;

// Admin full appointment CRUD + approve/reject/complete any appointment.
// Delegates every booking/conflict/workflow rule to IRandevuService.
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class RandevularController : Controller
{
    private readonly IRandevuService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public RandevularController(IRandevuService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? tarih, int? veterinerId, RandevuDurumu? durum, int page = 1)
    {
        var model = await _service.ListeleAdminRandevulariAsync(tarih, veterinerId, durum, page);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _service.GetAdminRandevuDetayAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _service.GetAdminFormSeceneklerAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminRandevuFormViewModel form)
    {
        if (!TimeOnly.TryParseExact(form.Saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var saat))
        {
            ModelState.AddModelError(nameof(form.Saat), _localizer["Validation_Required"].Value);
        }

        if (!ModelState.IsValid)
        {
            await _service.GetAdminFormSeceneklerAsync(form);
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

        var res = await _service.AdminOlusturAsync(dto);
        if (!res.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            await _service.GetAdminFormSeceneklerAsync(form);
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var detay = await _service.GetAdminRandevuDetayAsync(id);
        if (detay == null)
        {
            return NotFound();
        }

        var form = new AdminRandevuFormViewModel
        {
            Id = detay.Id,
            EvcilHayvanId = detay.EvcilHayvanId,
            HizmetId = detay.HizmetId,
            Tarih = DateOnly.FromDateTime(detay.Baslangic),
            VeterinerId = detay.VeterinerId,
            Saat = detay.Baslangic.ToString("HH:mm", CultureInfo.InvariantCulture),
            SahipNotu = detay.SahipNotu
        };

        await _service.GetAdminFormSeceneklerAsync(form);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminRandevuFormViewModel form)
    {
        form.Id = id;

        if (!TimeOnly.TryParseExact(form.Saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var saat))
        {
            ModelState.AddModelError(nameof(form.Saat), _localizer["Validation_Required"].Value);
        }

        if (!ModelState.IsValid)
        {
            await _service.GetAdminFormSeceneklerAsync(form);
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

        var res = await _service.AdminGuncelleAsync(id, dto);
        if (!res.BasariliMi)
        {
            if (res.Hata is RandevuHata.Bulunamadi) return NotFound();
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            await _service.GetAdminFormSeceneklerAsync(form);
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var detay = await _service.GetAdminRandevuDetayAsync(id);
        return detay == null ? NotFound() : View(detay);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var res = await _service.AdminSilAsync(id);
        if (!res.BasariliMi) return NotFound();

        TempData["AdminSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var res = await _service.OnaylaAsync(id);
        if (!res.BasariliMi)
        {
            TempData["AdminError"] = res.Hata!.ToDisplayName(_localizer);
        }
        else
        {
            TempData["AdminSuccess"] = _localizer["Vet_ApprovedSuccess"].Value;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id, string redNedeni)
    {
        var res = await _service.ReddetAsync(id, redNedeni);
        if (!res.BasariliMi)
        {
            TempData["AdminError"] = res.Hata!.ToDisplayName(_localizer);
        }
        else
        {
            TempData["AdminSuccess"] = _localizer["Vet_RejectedSuccess"].Value;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(int id)
    {
        var res = await _service.TamamlaAsync(id);
        if (!res.BasariliMi)
        {
            TempData["AdminError"] = res.Hata!.ToDisplayName(_localizer);
        }
        else
        {
            TempData["AdminSuccess"] = _localizer["Vet_CompletedSuccess"].Value;
        }
        return RedirectToAction(nameof(Index));
    }

    // Internal AJAX slot picker endpoint for Admin Create/Edit.
    [HttpGet]
    public async Task<IActionResult> UygunSaatler(int hizmetId, DateOnly tarih, int? haricRandevuId = null)
    {
        var hekimler = await _service.GetUygunSaatlerAsync(hizmetId, tarih, veterinerId: null, haricRandevuId: haricRandevuId);
        return Json(hekimler.Select(h => new
        {
            veterinerId = h.VeterinerId,
            adSoyad = h.AdSoyad,
            unvan = h.Unvan,
            fotografYolu = h.FotografYolu,
            saatler = h.Saatler.Select(s => s.ToString("HH:mm", CultureInfo.InvariantCulture)).ToList()
        }));
    }
}
