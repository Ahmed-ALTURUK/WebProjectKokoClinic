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
public class BlogYazilariController : Controller
{
    private readonly IIcerikYonetimService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public BlogYazilariController(IIcerikYonetimService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1) => View(await _service.BlogListeleAsync(q, page));

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _service.BlogGetirAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpGet]
    public IActionResult Create() => View(new BlogFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BlogFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var res = await _service.BlogOlusturAsync(form);
        if (!res.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.BlogGetirAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BlogFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var res = await _service.BlogGuncelleAsync(id, form);
        if (!res.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            return View(form);
        }

        TempData["AdminSuccess"] = _localizer["Admin_SavedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.BlogGetirAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var res = await _service.BlogSilAsync(id);
        if (!res.BasariliMi) return NotFound();

        TempData["AdminSuccess"] = _localizer["Admin_DeletedSuccess"].Value;
        return RedirectToAction(nameof(Index));
    }
}
