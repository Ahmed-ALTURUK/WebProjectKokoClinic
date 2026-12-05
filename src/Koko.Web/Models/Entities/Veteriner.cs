using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

public class Veteriner
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_AdSoyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Unvan")]
    public string Unvan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Biyografi")]
    public string Biyografi { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_FotografYolu")]
    public string? FotografYolu { get; set; }

    [Required]
    public string KullaniciId { get; set; } = string.Empty;
    public ApplicationUser? Kullanici { get; set; }

    [Display(Name = "Field_AktifMi")]
    public bool AktifMi { get; set; } = true;

    public ICollection<UzmanlikAlani> UzmanlikAlanlari { get; set; } = new List<UzmanlikAlani>();
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<VeterinerMusaitlik> Musaitlikler { get; set; } = new List<VeterinerMusaitlik>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
}
