using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

// Personal access token for API and MCP authentication.
// Plain token is shown once on creation; only SHA-256 hash and first 8 chars (Onek) are stored.
public class KisiselErisimAnahtari
{
    public int Id { get; set; }

    [Required]
    public string KullaniciId { get; set; } = string.Empty;
    public ApplicationUser? Kullanici { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [StringLength(64)]
    public string TokenHash { get; set; } = string.Empty;

    [Required]
    [StringLength(8)]
    public string Onek { get; set; } = string.Empty;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime? SonKullanimTarihi { get; set; }
    public bool IptalMi { get; set; }
}
