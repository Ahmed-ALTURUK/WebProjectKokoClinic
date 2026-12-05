using Koko.Web.Localization;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Controllers;

public class IletisimController : Controller
{
    private readonly IIletisimService _iletisimService;
    private readonly IKlinikOkumaService _klinikService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public IletisimController(
        IIletisimService iletisimService,
        IKlinikOkumaService klinikService,
        IStringLocalizer<SharedResource> localizer)
    {
        _iletisimService = iletisimService;
        _klinikService = klinikService;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Klinik = await _klinikService.GetLayoutBilgiAsync();
        return View(new IletisimFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(IletisimFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Klinik = await _klinikService.GetLayoutBilgiAsync();
            return View(form);
        }

        var result = await _iletisimService.GonderAsync(form);
        if (!result.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, result.Hata!.ToDisplayName(_localizer));
            ViewBag.Klinik = await _klinikService.GetLayoutBilgiAsync();
            return View(form);
        }

        TempData["IletisimBasarili"] = true;
        return RedirectToAction(nameof(Index));
    }
}
