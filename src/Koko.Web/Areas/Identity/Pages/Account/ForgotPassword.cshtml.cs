using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Koko.Web.Models.Entities;
using Koko.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Areas.Identity.Pages.Account;

public class ForgotPasswordModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEpostaGonderici _epostaGonderici;
    private readonly IWebHostEnvironment _env;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public ForgotPasswordModel(
        UserManager<ApplicationUser> userManager,
        IEpostaGonderici epostaGonderici,
        IWebHostEnvironment env,
        IStringLocalizer<SharedResource> localizer)
    {
        _userManager = userManager;
        _epostaGonderici = epostaGonderici;
        _env = env;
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
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var email = Input.Eposta.Trim();
        var user = await _userManager.FindByEmailAsync(email);

        // Always redirect to confirmation even if user does not exist (prevents account enumeration).
        if (user is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedCode = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var callbackUrl = Url.Page(
                "/Account/ResetPassword",
                pageHandler: null,
                values: new { area = "Identity", code = encodedCode, email = user.Email },
                protocol: Request.Scheme);

            if (!string.IsNullOrEmpty(callbackUrl))
            {
                var safeUrl = HtmlEncoder.Default.Encode(callbackUrl);
                var htmlBody = $"""
                    <div style="font-family: Arial, sans-serif; max-width: 560px; margin: 0 auto; padding: 24px; border: 1px solid #e2eef7; border-radius: 14px; background-color: #ffffff;">
                        <h2 style="color: #164A9E; margin-top: 0;">{_localizer["App_Name"]}</h2>
                        <p style="color: #222222; line-height: 1.6;">{_localizer["Auth_ResetEmailBodyIntro"]}</p>
                        <p style="text-align: center; margin: 28px 0;">
                            <a href="{safeUrl}" style="display: inline-block; background-color: #8CC63F; color: #ffffff; text-decoration: none; font-weight: bold; padding: 12px 28px; border-radius: 999px;">
                                {_localizer["Auth_ResetEmailButton"]}
                            </a>
                        </p>
                        <p style="color: #5f6c7b; font-size: 13px; line-height: 1.5;">{_localizer["Auth_ResetEmailFooter"]}</p>
                    </div>
                    """;

                await _epostaGonderici.GonderAsync(user.Email!, _localizer["Auth_ResetEmailSubject"], htmlBody, ct);

                // In Development mode without SMTP configured, expose the reset link on the confirmation page for easy testing.
                if (!_epostaGonderici.SmtpYapilandirildiMi && _env.IsDevelopment())
                {
                    TempData["DevResetLink"] = callbackUrl;
                }
            }
        }

        return RedirectToPage("./ForgotPasswordConfirmation");
    }
}
