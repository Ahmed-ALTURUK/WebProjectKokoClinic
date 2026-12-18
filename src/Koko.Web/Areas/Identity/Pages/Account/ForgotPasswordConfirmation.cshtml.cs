using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Koko.Web.Areas.Identity.Pages.Account;

public class ForgotPasswordConfirmationModel : PageModel
{
    public string? DevResetLink { get; private set; }

    public void OnGet()
    {
        DevResetLink = TempData["DevResetLink"] as string;
    }
}
