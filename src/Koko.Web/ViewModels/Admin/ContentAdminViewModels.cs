using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Koko.Web.ViewModels.Admin;

public class BlogFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(200, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Baslik")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(500, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ozet")]
    public string Ozet { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_Icerik")]
    public string Icerik { get; set; } = string.Empty;

    public string? MevcutGorselYolu { get; set; }

    [Display(Name = "Field_GorselYolu")]
    public IFormFile? Gorsel { get; set; }

    [Display(Name = "Field_YayinTarihi")]
    public DateTime YayinTarihi { get; set; } = DateTime.Today;
}

public class SssFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(300, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Soru")]
    public string Soru { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Cevap")]
    public string Cevap { get; set; } = string.Empty;

    [Display(Name = "Field_Sira")]
    public int Sira { get; set; } = 1;
}

public class MusteriYorumuFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AdSoyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Yorum")]
    public string Yorum { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_Puan")]
    public int Puan { get; set; } = 5;

    [Display(Name = "Field_YayindaMi")]
    public bool YayindaMi { get; set; } = true;
}

public class GaleriFotoFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Baslik")]
    public string Baslik { get; set; } = string.Empty;

    public string? MevcutGorselYolu { get; set; }

    [Display(Name = "Field_GorselYolu")]
    public IFormFile? Gorsel { get; set; }

    [Display(Name = "Field_Sira")]
    public int Sira { get; set; } = 1;
}

public class IletisimMesajiListeItemViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string Konu { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public bool OkunduMu { get; set; }
}

public class IletisimMesajiDetayViewModel : IletisimMesajiListeItemViewModel
{
    public string Mesaj { get; set; } = string.Empty;
}
