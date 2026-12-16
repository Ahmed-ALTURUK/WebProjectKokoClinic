using Koko.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace Koko.Web.Controllers;

public class BlogController : Controller
{
    private readonly IKlinikOkumaService _klinikService;

    public BlogController(IKlinikOkumaService klinikService)
    {
        _klinikService = klinikService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _klinikService.GetBlogYazilariAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        var model = await _klinikService.GetBlogDetayAsync(id);
        if (model == null)
        {
            return NotFound();
        }
        return View(model);
    }
}
