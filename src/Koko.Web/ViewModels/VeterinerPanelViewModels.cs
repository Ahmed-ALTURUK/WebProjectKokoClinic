using Koko.Web.Models.Enums;

namespace Koko.Web.ViewModels;

// Row model used in both Veteriner and Admin appointment lists.
public class YonetimRandevuSatirViewModel
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public string EvcilHayvanAd { get; set; } = string.Empty;
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string? SahipTelefon { get; set; }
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
    public bool TamamlanabilirMi { get; set; }
}

public class VeterinerDashboardViewModel
{
    public string HekimAdSoyad { get; set; } = string.Empty;
    public int BugunkuSayisi { get; set; }
    public int BekleyenSayisi { get; set; }
    public List<YonetimRandevuSatirViewModel> BugunkuRandevular { get; set; } = new();
}

public class VeterinerRandevularViewModel
{
    public DateOnly? Tarih { get; set; }
    public RandevuDurumu? Durum { get; set; }
    public List<YonetimRandevuSatirViewModel> Randevular { get; set; } = new();
}

public class HastaGecmisiViewModel
{
    public int EvcilHayvanId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public EvcilHayvanTuru Tur { get; set; }
    public string Irk { get; set; } = string.Empty;
    public DateOnly DogumTarihi { get; set; }
    public decimal Kilo { get; set; }
    public string? FotografYolu { get; set; }
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string? SahipTelefon { get; set; }
    public List<AsiKaydiSatirViewModel> Asilar { get; set; } = new();
    public List<HayvanRandevuSatirViewModel> Randevular { get; set; } = new();
}
