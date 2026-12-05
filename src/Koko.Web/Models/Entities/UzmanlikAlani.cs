using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

public class UzmanlikAlani
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ad")]
    public string Ad { get; set; } = string.Empty;

    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}
