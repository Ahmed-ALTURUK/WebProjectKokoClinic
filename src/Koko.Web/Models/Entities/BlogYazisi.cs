using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

public class BlogYazisi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(200, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Baslik")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(500, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ozet")]
    public string Ozet { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_Icerik")]
    public string Icerik { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_GorselYolu")]
    public string? GorselYolu { get; set; }

    [Display(Name = "Field_YayinTarihi")]
    public DateTime YayinTarihi { get; set; } = DateTime.Now;
}
