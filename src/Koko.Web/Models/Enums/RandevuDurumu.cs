using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Enums;

public enum RandevuDurumu
{
    [Display(Name = "RandevuDurumu_Bekliyor")]
    Bekliyor = 0,

    [Display(Name = "RandevuDurumu_Onaylandi")]
    Onaylandi = 1,

    [Display(Name = "RandevuDurumu_Reddedildi")]
    Reddedildi = 2,

    [Display(Name = "RandevuDurumu_Tamamlandi")]
    Tamamlandi = 3
}
