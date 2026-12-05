namespace Koko.Web.Models;

// Role names in one place, so we never mistype a string.
public static class Roles
{
    public const string Admin = "Admin";
    public const string Veteriner = "Veteriner";
    public const string Uye = "Uye";

    public static readonly string[] All = { Admin, Veteriner, Uye };
}
