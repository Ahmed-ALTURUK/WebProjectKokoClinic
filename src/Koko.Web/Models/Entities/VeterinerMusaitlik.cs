using System.ComponentModel.DataAnnotations;

namespace Koko.Web.Models.Entities;

// Weekly availability window for a veterinarian.
// BaslangicSaati < BitisSaati and non-overlapping windows per vet/day are enforced in service.
public class VeterinerMusaitlik
{
    public int Id { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    [Display(Name = "Field_Gun")]
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Field_BaslangicSaati")]
    public TimeOnly BaslangicSaati { get; set; }

    [Display(Name = "Field_BitisSaati")]
    public TimeOnly BitisSaati { get; set; }
}
