using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Koko.Web.Models.Entities;

// Our own user class: IdentityUser already has Email, PasswordHash, etc.
// We only add the extra fields we need.
// ErrorMessage / Name values are resource keys: they are translated from SharedResource.resx.
public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AdSoyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Telefon")]
    public string? Telefon { get; set; }
}
