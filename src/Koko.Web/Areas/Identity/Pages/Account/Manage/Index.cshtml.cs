using System.ComponentModel.DataAnnotations;
using Koko.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Koko.Web.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public IndexModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public string Eposta { get; set; } = string.Empty;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Validation_Required")]
        [StringLength(100, ErrorMessage = "Validation_MaxLength")]
        [Display(Name = "Field_AdSoyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Validation_MaxLength")]
        [Display(Name = "Field_Telefon")]
        public string? Telefon { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        Eposta = user.Email ?? string.Empty;
        Input = new InputModel
        {
            AdSoyad = user.AdSoyad,
            Telefon = user.Telefon
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            Eposta = user.Email ?? string.Empty;
            return Page();
        }

        user.AdSoyad = Input.AdSoyad.Trim();
        user.Telefon = string.IsNullOrWhiteSpace(Input.Telefon) ? null : Input.Telefon.Trim();

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            Eposta = user.Email ?? string.Empty;
            return Page();
        }

        await _signInManager.RefreshSignInAsync(user);

        TempData["ProfilGuncellendi"] = true;
        return RedirectToPage();
    }
}
