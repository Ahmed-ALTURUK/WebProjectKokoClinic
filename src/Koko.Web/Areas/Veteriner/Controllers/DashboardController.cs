using Koko.Web.Models;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Areas.Veteriner.Controllers;

[Area("Veteriner")]
[Authorize(Roles = Roles.Veteriner)]
public class DashboardController : Controller
{
    private readonly IRandevuService _randevuService;

    public DashboardController(IRandevuService randevuService)
    {
        _randevuService = randevuService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _randevuService.GetVeterinerDashboardAsync();
        return View(model);
    }
}
