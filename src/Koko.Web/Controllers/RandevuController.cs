using Koko.Web.Models;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

// Login is required to access "Randevu Al" and "Randevularım". Full booking flow is completed on Day 6.
[Authorize]
public class RandevuController : Controller
{
    private readonly IKlinikOkumaService _klinikService;

    public RandevuController(IKlinikOkumaService klinikService)
    {
        _klinikService = klinikService;
    }

    [HttpGet]
    public async Task<IActionResult> Al(int? hizmetId, DateOnly? tarih)
    {
        var layout = await _klinikService.GetLayoutBilgiAsync();
        ViewBag.SecilenHizmet = layout.Hizmetler.FirstOrDefault(h => h.Id == hizmetId)?.Ad;
        ViewBag.SecilenTarih = tarih ?? DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        return View();
    }

    [Authorize(Roles = Roles.Uye)]
    [HttpGet]
    public IActionResult Randevularim()
    {
        return View();
    }
}
