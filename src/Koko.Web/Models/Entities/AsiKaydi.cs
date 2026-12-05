using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

public class AsiKaydi
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AsiAdi")]
    public string AsiAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_YapildigiTarih")]
    public DateOnly YapildigiTarih { get; set; }

    [Display(Name = "Field_SonrakiDozTarihi")]
    public DateOnly? SonrakiDozTarihi { get; set; }

    public int? VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Notlar")]
    public string? Notlar { get; set; }
}
