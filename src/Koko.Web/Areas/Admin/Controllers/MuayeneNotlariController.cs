using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Admin.Controllers;

// Admin can view and delete examination notes (cannot create/edit clinical notes).
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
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
    public async Task<IActionResult> Details(int randevuId)
    {
        var model = await _service.GetDetayByRandevuAsync(randevuId);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int randevuId)
    {
        var res = await _service.SilAsync(randevuId);
        if (!res.BasariliMi)
        {
            if (res.Hata is MuayeneNotuHata.Bulunamadi) return NotFound();
            return Forbid();
        }

        TempData["AdminSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        return RedirectToAction("Index", "Dashboard");
    }
}
