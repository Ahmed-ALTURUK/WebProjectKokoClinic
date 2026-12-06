namespace Koko.Web.Models.Enums;

// Specific business error codes returned by RandevuService.
// Translated in the UI via SharedResource ("RandevuHata_<Name>").
public enum RandevuHata
{
    Bulunamadi = 1,
    Yetkisiz = 2,
    GecmisTarih = 3,
    HizmetVerilmiyor = 4,
    KlinikKapali = 5,
    HekimMusaitDegil = 6,
    HekimCakisma = 7,
    HayvanCakisma = 8,
    SadeceBekliyorDuzenlenebilir = 9,
    GecersizDurumGecisi = 10,
    RedNedeniZorunlu = 11,
    BaslamadanTamamlanamaz = 12
}
