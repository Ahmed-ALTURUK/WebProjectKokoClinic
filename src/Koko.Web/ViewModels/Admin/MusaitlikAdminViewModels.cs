using System.ComponentModel.DataAnnotations;

namespace Koko.Web.ViewModels.Admin;

public class MusaitlikListeItemViewModel
{
    public int Id { get; set; }
    public int VeterinerId { get; set; }
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public DayOfWeek Gun { get; set; }
    public TimeOnly BaslangicSaati { get; set; }
    public TimeOnly BitisSaati { get; set; }
}

public class MusaitlikFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_Veteriner")]
    public int VeterinerId { get; set; }

    [Display(Name = "Field_Gun")]
    public DayOfWeek Gun { get; set; } = DayOfWeek.Monday;

    [Display(Name = "Field_BaslangicSaati")]
    public TimeOnly BaslangicSaati { get; set; } = new(9, 0);

    [Display(Name = "Field_BitisSaati")]
    public TimeOnly BitisSaati { get; set; } = new(17, 0);

    public List<SecimItemViewModel> Veterinerler { get; set; } = new();
}
