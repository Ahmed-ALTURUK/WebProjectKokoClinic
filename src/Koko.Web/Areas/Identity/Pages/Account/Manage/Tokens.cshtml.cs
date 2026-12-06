using System.ComponentModel.DataAnnotations;
using Koko.Web.Localization;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class TokensModel : PageModel
{
    private readonly IKisiselErisimAnahtariService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public TokensModel(IKisiselErisimAnahtariService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    public List<ErisimAnahtariItemViewModel> Anahtarlar { get; set; } = new();

    [BindProperty]
    public CreateInput Input { get; set; } = new();

    public class CreateInput
    {
        [Required(ErrorMessage = "Validation_Required")]
        [StringLength(100, ErrorMessage = "Validation_MaxLength")]
        [Display(Name = "Field_Ad")]
        public string Ad { get; set; } = string.Empty;
    }

    public async Task OnGetAsync()
    {
        Anahtarlar = await _service.ListeleBenimAnahtarlarimAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            Anahtarlar = await _service.ListeleBenimAnahtarlarimAsync();
            return Page();
        }

        var res = await _service.OlusturAsync(Input.Ad);
        if (!res.BasariliMi)
        {
            ModelState.AddModelError(string.Empty, res.Hata!.ToDisplayName(_localizer));
            Anahtarlar = await _service.ListeleBenimAnahtarlarimAsync();
            return Page();
        }

        // Plain token is passed via TempData so it is shown ONCE and disappears on reload.
        TempData["YeniAcikAnahtar"] = res.Deger!.AcikAnahtar;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRevokeAsync(int id)
    {
        var res = await _service.IptalEtAsync(id);
        if (!res.BasariliMi)
        {
            return NotFound();
        }

        TempData["TokenSuccess"] = _localizer["Tokens_RevokedSuccess"].Value;
        return RedirectToPage();
    }
}
