using System.ComponentModel.DataAnnotations;
using Koko.Web.Models.Enums;

namespace Koko.Web.Dtos;

// Free start times for one veterinarian on a given date and service.
public class UygunSaatlerHekimDto
{
    public int VeterinerId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string? FotografYolu { get; set; }
    public List<TimeOnly> Saatler { get; set; } = new();
}

// Veterinarian offering a service with at least one free slot on the requested date.
public class UygunHekimDto
{
    public int VeterinerId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string? FotografYolu { get; set; }
    public int MusaitSlotSayisi { get; set; }
}

// Input DTO for creating or updating an appointment (used by MVC, API, and MCP).
public class RandevuOlusturDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    public int HizmetId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    public int VeterinerId { get; set; }

    public DateTime Baslangic { get; set; }

    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    public string? SahipNotu { get; set; }
}

// Summary DTO for appointment lists.
public class RandevuOzetDto
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public string EvcilHayvanAd { get; set; } = string.Empty;
    public int HizmetId { get; set; }
    public string HizmetAd { get; set; } = string.Empty;
    public int VeterinerId { get; set; }
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public RandevuDurumu Durum { get; set; }
    public string? SahipNotu { get; set; }
    public string? RedNedeni { get; set; }
    public bool MuayeneNotuVar { get; set; }
}

// Full details of a member's appointment (including optional MuayeneNotu).
public class RandevuDetayDto : RandevuOzetDto
{
    public DateTime OlusturmaTarihi { get; set; }
    public string? MuayeneBulgular { get; set; }
    public string? MuayeneTani { get; set; }
    public string? MuayeneTedavi { get; set; }
    public string? MuayeneNotlar { get; set; }
    public DateTime? MuayeneTarih { get; set; }
}
