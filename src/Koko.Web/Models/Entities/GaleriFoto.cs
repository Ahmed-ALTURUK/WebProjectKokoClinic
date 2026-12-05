using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

public class GaleriFoto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Baslik")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(300, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_GorselYolu")]
    public string GorselYolu { get; set; } = string.Empty;

    [Display(Name = "Field_Sira")]
    public int Sira { get; set; }
}
