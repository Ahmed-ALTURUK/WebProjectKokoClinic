using System.ComponentModel.DataAnnotations;

namespace Koko.Web.ViewModels;

public class IletisimFormViewModel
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
    [StringLength(200, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Konu")]
    public string Konu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Mesaj")]
    public string Mesaj { get; set; } = string.Empty;
}
