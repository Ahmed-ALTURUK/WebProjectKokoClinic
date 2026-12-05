using System.Globalization;

namespace Koko.Web.Localization;

// The cultures the site supports. Used by Program.cs and LanguageController.
public static class AppCultures
{
    public const string Default = "tr";

    public static readonly string[] Supported = { "tr", "en", "ar" };

    // Arabic is the only right-to-left language.
    public static bool IsRtl(CultureInfo culture) => culture.TwoLetterISOLanguageName == "ar";
}
