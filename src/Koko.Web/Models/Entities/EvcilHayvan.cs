using System.ComponentModel.DataAnnotations;
using Koko.Web.Models.Enums;

namespace Koko.Web.Models.Entities;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_Tur")]
    public EvcilHayvanTuru Tur { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Irk")]
    public string Irk { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_DogumTarihi")]
    public DateOnly DogumTarihi { get; set; }

    [Range(typeof(decimal), "0.01", "200", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_Kilo")]
    public decimal Kilo { get; set; }

    [StringLength(300, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_FotografYolu")]
    public string? FotografYolu { get; set; }

    [Required]
    public string SahipId { get; set; } = string.Empty;
    public ApplicationUser? Sahip { get; set; }

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
