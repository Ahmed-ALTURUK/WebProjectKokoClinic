using Koko.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Areas.Veteriner.Controllers;

// Veteriner area dashboard (expanded on Days 5 & 7).
[Area("Veteriner")]
[Authorize(Roles = Roles.Veteriner)]
public class DashboardController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
