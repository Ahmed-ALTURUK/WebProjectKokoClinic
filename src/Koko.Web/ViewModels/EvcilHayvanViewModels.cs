using System.ComponentModel.DataAnnotations;
using Koko.Web.Models.Enums;
using Microsoft.AspNetCore.Http;

namespace Koko.Web.ViewModels;

public class EvcilHayvanKartViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public EvcilHayvanTuru Tur { get; set; }
    public string Irk { get; set; } = string.Empty;
    public DateOnly DogumTarihi { get; set; }
    public decimal Kilo { get; set; }
    public string? FotografYolu { get; set; }
    public int RandevuSayisi { get; set; }
    public int YaklasanAsiSayisi { get; set; }
}

public class EvcilHayvanFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_Tur")]
    public EvcilHayvanTuru Tur { get; set; } = EvcilHayvanTuru.Kedi;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Field_Irk")]
    public string Irk { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Field_DogumTarihi")]
    public DateOnly DogumTarihi { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(-1));

    [Range(typeof(decimal), "0.01", "200", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Validation_Range")]
    [Display(Name = "Field_Kilo")]
    public decimal Kilo { get; set; } = 3m;

    public string? MevcutFotografYolu { get; set; }

    [Display(Name = "Field_FotografYolu")]
    public IFormFile? Fotograf { get; set; }
}

public class AsiKaydiSatirViewModel
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = string.Empty;
    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }
    public string? VeterinerAdSoyad { get; set; }
    public string? Notlar { get; set; }
    public bool YaklasanMi { get; set; }
}

public class MuayeneNotuOzetViewModel
{
    public string Bulgular { get; set; } = string.Empty;
    public string Tani { get; set; } = string.Empty;
    public string Tedavi { get; set; } = string.Empty;
    public string? Notlar { get; set; }
    public DateTime Tarih { get; set; }
}

public class HayvanRandevuSatirViewModel
{
    public int Id { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string HizmetAd { get; set; } = string.Empty;
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public RandevuDurumu Durum { get; set; }
    public decimal Ucret { get; set; }
    public string? RedNedeni { get; set; }
    public MuayeneNotuOzetViewModel? MuayeneNotu { get; set; }
}

public class EvcilHayvanDetayViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public EvcilHayvanTuru Tur { get; set; }
    public string Irk { get; set; } = string.Empty;
    public DateOnly DogumTarihi { get; set; }
    public decimal Kilo { get; set; }
    public string? FotografYolu { get; set; }
    public List<AsiKaydiSatirViewModel> Asilar { get; set; } = new();
    public List<HayvanRandevuSatirViewModel> Randevular { get; set; } = new();
}
