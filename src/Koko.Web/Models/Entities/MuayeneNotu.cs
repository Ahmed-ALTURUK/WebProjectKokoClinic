using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

// 1-1 medical note written by the vet after a Tamamlandi appointment.
public class MuayeneNotu
{
    public int Id { get; set; }

    public int RandevuId { get; set; }
    public Randevu? Randevu { get; set; }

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

    [Display(Name = "Field_Tarih")]
    public DateTime Tarih { get; set; } = DateTime.Now;
}
