using System.ComponentModel.DataAnnotations;
using Koko.Web.ViewModels.Admin;

namespace Koko.Web.ViewModels;

public class AsiKaydiListeItemViewModel
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public string EvcilHayvanAd { get; set; } = string.Empty;
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string AsiAdi { get; set; } = string.Empty;
    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }
    public string? VeterinerAdSoyad { get; set; }
    public string? Notlar { get; set; }
    public bool YaklasanMi { get; set; }
}

public class AsiKaydiFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_EvcilHayvan")]
    public int EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AsiAdi")]
    public string AsiAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_YapildigiTarih")]
    public DateOnly YapildigiTarih { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Field_SonrakiDozTarihi")]
    public DateOnly? SonrakiDozTarihi { get; set; }

    [Display(Name = "Field_Veteriner")]
    public int? VeterinerId { get; set; }

    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Notlar")]
    public string? Notlar { get; set; }

    public List<SecimItemViewModel> Hayvanlar { get; set; } = new();
    public List<SecimItemViewModel> Veterinerler { get; set; } = new();
}
