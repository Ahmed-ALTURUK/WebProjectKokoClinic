using Microsoft.Extensions.Localization;

namespace Koko.Web.Localization;

public static class EnumExtensions
{
    // Gives the translated name of an enum value.
    // Resource key format: "<EnumTypeName>_<ValueName>", for example "EvcilHayvanTuru_Kedi".
    // If the key is missing, the plain value name is shown.
    public static string ToDisplayName(this Enum value, IStringLocalizer localizer)
    {
        var key = $"{value.GetType().Name}_{value}";
        var text = localizer[key];
        return text.ResourceNotFound ? value.ToString() : text.Value;
    }
}
