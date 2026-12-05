using Koko.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

// Member pets pages (completed on Day 5).
[Authorize(Roles = Roles.Uye)]
public class HayvanlarimController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
