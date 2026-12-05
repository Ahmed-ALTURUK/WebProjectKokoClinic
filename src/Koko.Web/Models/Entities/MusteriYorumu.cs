using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

public class MusteriYorumu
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
