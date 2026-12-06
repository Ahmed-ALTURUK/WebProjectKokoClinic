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
public class CalismaSaatleriController : Controller
{
    private readonly IKlinikAyarService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public CalismaSaatleriController(IKlinikAyarService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _service.GetCalismaSaatleriAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(List<CalismaSaatiEditItemViewModel> saatler)
    {
        if (!ModelState.IsValid) return View(saatler);

        var result = await _service.GuncelleCalismaSaatleriAsync(saatler);
        if (!result.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, result.Hata!.ToDisplayName(_localizer));
            return View(saatler);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }
}
