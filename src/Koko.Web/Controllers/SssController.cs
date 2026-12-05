using Koko.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

public class SssController : Controller
{
    private readonly IKlinikOkumaService _klinikService;

    public SssController(IKlinikOkumaService klinikService)
    {
        _klinikService = klinikService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _klinikService.GetSssAsync();
        return View(model);
    }
}
