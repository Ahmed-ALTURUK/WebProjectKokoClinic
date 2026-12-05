using System.ComponentModel.DataAnnotations;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IStringLocalizer<SharedResource> localizer)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _localizer = localizer;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Validation_Required")]
        [StringLength(100, ErrorMessage = "Validation_MaxLength")]
        [Display(Name = "Field_AdSoyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Validation_MaxLength")]
        [Display(Name = "Field_Telefon")]
        public string? Telefon { get; set; }

        [Required(ErrorMessage = "Validation_Required")]
        [EmailAddress(ErrorMessage = "Validation_Email")]
        [StringLength(150, ErrorMessage = "Validation_MaxLength")]
        [Display(Name = "Field_Eposta")]
        public string Eposta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Validation_Required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Validation_PasswordLength")]
        [DataType(DataType.Password)]
        [Display(Name = "Field_Sifre")]
        public string Sifre { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare(nameof(Sifre), ErrorMessage = "Validation_PasswordMismatch")]
        [Display(Name = "Field_SifreTekrar")]
        public string SifreTekrar { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var email = Input.Eposta.Trim();
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing != null)
        {
            ModelState.AddModelError(nameof(Input) + "." + nameof(Input.Eposta), _localizer["Auth_EmailAlreadyUsed"]);
            return Page();
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            AdSoyad = Input.AdSoyad.Trim(),
            Telefon = string.IsNullOrWhiteSpace(Input.Telefon) ? null : Input.Telefon.Trim()
        };

        var result = await _userManager.CreateAsync(user, Input.Sifre);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, _localizer["Auth_RegistrationFailed"]);
            return Page();
        }

        // Self-registered pet owners always receive role Uye (vet accounts are created only by Admin).
        await _userManager.AddToRoleAsync(user, Roles.Uye);
        await _signInManager.SignInAsync(user, isPersistent: false);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }
        return LocalRedirect("~/");
    }
}
