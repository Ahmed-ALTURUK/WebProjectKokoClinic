using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Koko.Web.Models.Entities;

// Our own user class: IdentityUser already has Email, PasswordHash, etc.
// We only add the extra fields we need.
public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefon { get; set; }
}
