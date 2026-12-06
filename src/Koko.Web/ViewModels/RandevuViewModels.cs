using System.ComponentModel.DataAnnotations;
using Koko.Web.Dtos;
using Koko.Web.Models.Enums;

namespace Koko.Web.ViewModels;

// Form ViewModel used for both "Randevu Al" (Create) and editing a pending appointment.
public class RandevuAlFormViewModel
{
    public int? Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_EvcilHayvan")]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_Hizmet")]
    public int HizmetId { get; set; }

    [Display(Name = "QuickBook_DateLabel")]
    public DateOnly Tarih { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_Veteriner")]
    public int VeterinerId { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Booking_TimeLabel")]
    public string Saat { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_SahipNotu")]
    public string? SahipNotu { get; set; }

    public List<EvcilHayvanKartViewModel> Hayvanlar { get; set; } = new();
    public List<HizmetKartViewModel> Hizmetler { get; set; } = new();
}

// ViewModel for "Randevularım" list with optional status filter.
public class RandevularimViewModel
{
    public RandevuDurumu? SecilenDurum { get; set; }
    public List<RandevuOzetDto> Randevular { get; set; } = new();
}
