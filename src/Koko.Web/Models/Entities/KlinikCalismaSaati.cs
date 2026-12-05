using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

// One row per DayOfWeek (7 rows total).
public class KlinikCalismaSaati
{
    public int Id { get; set; }

    [Display(Name = "Field_Gun")]
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Field_AcilisSaati")]
    public TimeOnly AcilisSaati { get; set; }

    [Display(Name = "Field_KapanisSaati")]
    public TimeOnly KapanisSaati { get; set; }

    [Display(Name = "Field_KapaliMi")]
    public bool KapaliMi { get; set; }
}
