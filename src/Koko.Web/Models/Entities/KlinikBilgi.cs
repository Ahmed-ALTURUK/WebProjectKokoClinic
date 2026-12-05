using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

// Single-row table holding KOKO clinic contact and About information.
public class KlinikBilgi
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
