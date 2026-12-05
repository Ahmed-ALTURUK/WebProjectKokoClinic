using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Koko.Web.Models.Entities;

// Our own user class: IdentityUser already has Email, PasswordHash, etc.
// We only add the extra fields and navigation properties we need.
public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AdSoyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Telefon")]
    public string? Telefon { get; set; }

    public Veteriner? Veteriner { get; set; }
    public ICollection<EvcilHayvan> EvcilHayvanlar { get; set; } = new List<EvcilHayvan>();
    public ICollection<KisiselErisimAnahtari> ErisimAnahtarlari { get; set; } = new List<KisiselErisimAnahtari>();
}
