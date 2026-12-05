using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Enums;

public enum EvcilHayvanTuru
{
    [Display(Name = "EvcilHayvanTuru_Kedi")]
    Kedi = 1,

    [Display(Name = "EvcilHayvanTuru_Kopek")]
    Kopek = 2,

    [Display(Name = "EvcilHayvanTuru_Kus")]
    Kus = 3,

    [Display(Name = "EvcilHayvanTuru_Tavsan")]
    Tavsan = 4,

    [Display(Name = "EvcilHayvanTuru_Hamster")]
    Hamster = 5,

    [Display(Name = "EvcilHayvanTuru_Surungen")]
    Surungen = 6,

    [Display(Name = "EvcilHayvanTuru_Diger")]
    Diger = 7
}
