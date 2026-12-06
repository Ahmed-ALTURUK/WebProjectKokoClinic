using System.ComponentModel.DataAnnotations;

namespace Koko.Web.ViewModels;

public class MuayeneNotuFormViewModel
{
    public int RandevuId { get; set; }

    // Display-only context for the form header.
    public string EvcilHayvanAd { get; set; } = string.Empty;
    public string HizmetAd { get; set; } = string.Empty;
    public DateTime Baslangic { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Bulgular")]
    public string Bulgular { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Tani")]
    public string Tani { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Tedavi")]
    public string Tedavi { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Notlar")]
    public string? Notlar { get; set; }
}

public class MuayeneNotuDetayViewModel
{
    public int Id { get; set; }
    public int RandevuId { get; set; }
    public string EvcilHayvanAd { get; set; } = string.Empty;
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string HizmetAd { get; set; } = string.Empty;
    public DateTime RandevuBaslangic { get; set; }
    public string Bulgular { get; set; } = string.Empty;
    public string Tani { get; set; } = string.Empty;
    public string Tedavi { get; set; } = string.Empty;
    public string? Notlar { get; set; }
    public DateTime Tarih { get; set; }
}
