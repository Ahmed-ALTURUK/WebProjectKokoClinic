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
public class KlinikBilgiController : Controller
{
    private readonly IKlinikAyarService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public KlinikBilgiController(IKlinikAyarService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var model = await _service.GetKlinikBilgiAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(KlinikBilgiFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var result = await _service.GuncelleKlinikBilgiAsync(form);
        if (!result.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, result.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Edit));
    }
}
