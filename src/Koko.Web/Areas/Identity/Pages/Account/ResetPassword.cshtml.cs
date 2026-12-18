using System.ComponentModel.DataAnnotations;
using System.Text;
using Koko.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Identity.Pages.Account;

public class ResetPasswordModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public ResetPasswordModel(
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResource> localizer)
    {
        _userManager = userManager;
        _localizer = localizer;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Validation_Required")]
        [EmailAddress(ErrorMessage = "Validation_Email")]
        [Display(Name = "Field_Eposta")]
        public string Eposta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Validation_Required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Validation_PasswordLength")]
        [DataType(DataType.Password)]
        [Display(Name = "Field_YeniSifre")]
        public string YeniSifre { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare(nameof(YeniSifre), ErrorMessage = "Validation_PasswordMismatch")]
        [Display(Name = "Field_SifreTekrar")]
        public string SifreTekrar { get; set; } = string.Empty;

        [Required]
        public string Kod { get; set; } = string.Empty;
    }

    public IActionResult OnGet(string? code = null, string? email = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return RedirectToPage("./ForgotPassword");
        }

        Input = new InputModel
        {
            Kod = code,
            Eposta = email ?? string.Empty
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        string decodedToken;
        try
        {
            decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Input.Kod));
        }
        catch (FormatException)
        {
            ModelState.AddModelError(string.Empty, _localizer["Auth_ResetInvalidToken"]);
            return Page();
        }

        var user = await _userManager.FindByEmailAsync(Input.Eposta.Trim());
        if (user is null)
        {
            // Do not reveal whether the email exists.
            return RedirectToPage("./ResetPasswordConfirmation");
        }

        var result = await _userManager.ResetPasswordAsync(user, decodedToken, Input.YeniSifre);
        if (result.Succeeded)
        {
            return RedirectToPage("./ResetPasswordConfirmation");
        }

        ModelState.AddModelError(string.Empty, _localizer["Auth_ResetInvalidToken"]);
        return Page();
    }
}
