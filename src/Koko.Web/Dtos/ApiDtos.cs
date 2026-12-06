namespace Koko.Web.Dtos;

public class HizmetOzetApiDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}

public class VeterinerApiDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string Biyografi { get; set; } = string.Empty;
    public string? FotografYolu { get; set; }
    public List<string> UzmanlikAlanlari { get; set; } = new();
    public List<HizmetOzetApiDto> Hizmetler { get; set; } = new();
}

public class UygunSaatlerApiDto
{
    public int VeterinerId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public List<string> Saatler { get; set; } = new();
}

public class AsiKaydiApiDto
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = string.Empty;
    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }
    public string? VeterinerAdSoyad { get; set; }
    public string? Notlar { get; set; }
}

public class HayvanAsilarApiDto
{
    public int EvcilHayvanId { get; set; }
    public List<AsiKaydiApiDto> Gecmis { get; set; } = new();
    public List<AsiKaydiApiDto> Yaklasan { get; set; } = new();
}

public class HizmetRaporSatirDto
{
    public int HizmetId { get; set; }
    public string HizmetAd { get; set; } = string.Empty;
    public int RandevuSayisi { get; set; }
    public decimal Ciro { get; set; }
}

public class HizmetRaporuApiDto
{
    public DateOnly? Baslangic { get; set; }
    public DateOnly? Bitis { get; set; }
    public int ToplamRandevu { get; set; }
    public decimal ToplamCiro { get; set; }
    public List<HizmetRaporSatirDto> Hizmetler { get; set; } = new();
}
