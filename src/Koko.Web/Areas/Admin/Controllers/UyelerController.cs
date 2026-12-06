using Koko.Web.Models;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class UyelerController : Controller
{
    private readonly IAdminDashboardService _service;

    public UyelerController(IAdminDashboardService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        var model = await _service.GetUyelerAsync(q, page);
        return View(model);
    }
}
