using Koko.Web.Localization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Controllers;

public class LanguageController : Controller
{
    // Saves the chosen language in a cookie, then goes back to the page the user was on.
    [HttpGet]
    public IActionResult Set(string culture, string? returnUrl)
    {
        // Only accept our 3 cultures; anything else falls back to the default.
        if (!AppCultures.Supported.Contains(culture))
        {
            culture = AppCultures.Default;
        }

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });

        // Open-redirect protection: only redirect to a local URL of our own site.
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
