using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

public class Hizmet
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Aciklama")]
    public string Aciklama { get; set; } = string.Empty;

    [Range(5, 480, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_SureDakika")]
    public int SureDakika { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_Ucret")]
    public decimal Ucret { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(50, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_IkonAdi")]
    public string IkonAdi { get; set; } = "paw";

    [Display(Name = "Field_AktifMi")]
    public bool AktifMi { get; set; } = true;

    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
