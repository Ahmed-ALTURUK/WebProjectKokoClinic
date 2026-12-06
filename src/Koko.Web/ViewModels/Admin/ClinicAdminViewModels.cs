using System.ComponentModel.DataAnnotations;

namespace Koko.Web.ViewModels.Admin;

public class HizmetListeItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string IkonAdi { get; set; } = "paw";
    public bool AktifMi { get; set; }
    public int RandevuSayisi { get; set; }
}

public class HizmetDetayAdminViewModel : HizmetListeItemViewModel
{
    public string Aciklama { get; set; } = string.Empty;
    public List<string> Veterinerler { get; set; } = new();
}

public class HizmetFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Aciklama")]
    public string Aciklama { get; set; } = string.Empty;

    [Range(5, 480, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_SureDakika")]
    public int SureDakika { get; set; } = 30;

    [Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_Ucret")]
    public decimal Ucret { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(50, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_IkonAdi")]
    public string IkonAdi { get; set; } = "paw";

    [Display(Name = "Field_AktifMi")]
    public bool AktifMi { get; set; } = true;
}

public class UzmanlikListeItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int VeterinerSayisi { get; set; }
}

public class UzmanlikDetayAdminViewModel : UzmanlikListeItemViewModel
{
    public List<string> Veterinerler { get; set; } = new();
}

public class UzmanlikFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ad")]
    public string Ad { get; set; } = string.Empty;
}

public class CalismaSaatiEditItemViewModel
{
    public int Id { get; set; }
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Field_AcilisSaati")]
    public TimeOnly AcilisSaati { get; set; }

    [Display(Name = "Field_KapanisSaati")]
    public TimeOnly KapanisSaati { get; set; }

    [Display(Name = "Field_KapaliMi")]
    public bool KapaliMi { get; set; }
}

public class KlinikBilgiFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(500, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Adres")]
    public string Adres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(20, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Telefon")]
    public string Telefon { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(20, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AcilTelefon")]
    public string AcilTelefon { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [EmailAddress(ErrorMessage = "Validation_Email")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Eposta")]
    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(4000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_HakkimizdaMetni")]
    public string HakkimizdaMetni { get; set; } = string.Empty;
}
