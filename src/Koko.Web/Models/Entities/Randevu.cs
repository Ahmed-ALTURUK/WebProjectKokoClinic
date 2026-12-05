using System.ComponentModel.DataAnnotations;
using Koko.Web.Models.Enums;

namespace Koko.Web.Models.Entities;

// SureDakika and Ucret are copied from Hizmet when the appointment is booked,
// so historical appointment prices/durations do not change if Hizmet is edited later.
public class Randevu
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    [Display(Name = "Field_Baslangic")]
    public DateTime Baslangic { get; set; }

    [Display(Name = "Field_Bitis")]
    public DateTime Bitis { get; set; }

    [Range(5, 480, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_SureDakika")]
    public int SureDakika { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_Ucret")]
    public decimal Ucret { get; set; }

    [Display(Name = "Field_Durum")]
    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_SahipNotu")]
    public string? SahipNotu { get; set; }

    [StringLength(500, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_RedNedeni")]
    public string? RedNedeni { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime GuncellemeTarihi { get; set; } = DateTime.Now;

    public MuayeneNotu? MuayeneNotu { get; set; }
}
