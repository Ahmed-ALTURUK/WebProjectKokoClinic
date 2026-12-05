using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

// Frequently asked question (Sıkça Sorulan Sorular).
public class Sss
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
    public int Sira { get; set; }
}
