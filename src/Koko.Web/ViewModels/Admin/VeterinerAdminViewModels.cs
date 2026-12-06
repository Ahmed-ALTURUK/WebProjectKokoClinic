using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Koko.Web.ViewModels.Admin;

public class SecimItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
}

public class VeterinerListeItemViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string? FotografYolu { get; set; }
    public bool AktifMi { get; set; }
    public int RandevuSayisi { get; set; }
    public List<string> Uzmanliklar { get; set; } = new();
}

public class VeterinerDetayAdminViewModel : VeterinerListeItemViewModel
{
    public string Biyografi { get; set; } = string.Empty;
    public List<string> Hizmetler { get; set; } = new();
}

public class VeterinerCreateViewModel
{
    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AdSoyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [EmailAddress(ErrorMessage = "Validation_Email")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Eposta")]
    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Validation_PasswordLength")]
    [DataType(DataType.Password)]
    [Display(Name = "Field_IlkSifre")]
    public string IlkSifre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Unvan")]
    public string Unvan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Biyografi")]
    public string Biyografi { get; set; } = string.Empty;

    [Display(Name = "Field_FotografYolu")]
    public IFormFile? Fotograf { get; set; }

    public List<int> SeciliUzmanlikIdler { get; set; } = new();
    public List<int> SeciliHizmetIdler { get; set; } = new();

    public List<SecimItemViewModel> TumUzmanliklar { get; set; } = new();
    public List<SecimItemViewModel> TumHizmetler { get; set; } = new();
}

public class VeterinerEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AdSoyad")]
    public string AdSoyad { get; set; } = string.Empty;

    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Unvan")]
    public string Unvan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Biyografi")]
    public string Biyografi { get; set; } = string.Empty;

    public string? MevcutFotografYolu { get; set; }

    [Display(Name = "Field_FotografYolu")]
    public IFormFile? Fotograf { get; set; }

    [Display(Name = "Field_AktifMi")]
    public bool AktifMi { get; set; } = true;

    public List<int> SeciliUzmanlikIdler { get; set; } = new();
    public List<int> SeciliHizmetIdler { get; set; } = new();

    public List<SecimItemViewModel> TumUzmanliklar { get; set; } = new();
    public List<SecimItemViewModel> TumHizmetler { get; set; } = new();
}
