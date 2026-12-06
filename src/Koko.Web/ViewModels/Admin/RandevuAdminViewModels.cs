using System.ComponentModel.DataAnnotations;
using Koko.Web.Models.Enums;

namespace Koko.Web.ViewModels.Admin;

public class SecimOgesiViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
}

public class AdminRandevuListeViewModel
{
    public DateOnly? Tarih { get; set; }
    public int? VeterinerId { get; set; }
    public RandevuDurumu? Durum { get; set; }
    public PagedResult<YonetimRandevuSatirViewModel> Sayfa { get; set; } = new();
    public List<SecimOgesiViewModel> Veterinerler { get; set; } = new();
}

public class AdminRandevuFormViewModel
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

    public List<SecimOgesiViewModel> Hayvanlar { get; set; } = new();
    public List<HizmetKartViewModel> Hizmetler { get; set; } = new();
}
