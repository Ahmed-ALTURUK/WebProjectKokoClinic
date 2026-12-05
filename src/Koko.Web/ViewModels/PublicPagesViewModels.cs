namespace Koko.Web.ViewModels;

public class CalismaSaatiSatirViewModel
{
    public DayOfWeek Gun { get; set; }
    public TimeOnly AcilisSaati { get; set; }
    public TimeOnly KapanisSaati { get; set; }
    public bool KapaliMi { get; set; }
}

public class HakkimizdaViewModel
{
    public string Ad { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string AcilTelefon { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string HakkimizdaMetni { get; set; } = string.Empty;
    public List<CalismaSaatiSatirViewModel> CalismaSaatleri { get; set; } = new();
}

public class HizmetListeViewModel
{
    public string? Arama { get; set; }
    public List<HizmetKartViewModel> Hizmetler { get; set; } = new();
}

public class HizmetDetayViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string IkonAdi { get; set; } = "paw";
    public List<VeterinerKartViewModel> SunanHekimler { get; set; } = new();
}

public class VeterinerMusaitlikSatirViewModel
{
    public DayOfWeek Gun { get; set; }
    public TimeOnly BaslangicSaati { get; set; }
    public TimeOnly BitisSaati { get; set; }
}

public class VeterinerDetayViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string Biyografi { get; set; } = string.Empty;
    public string? FotografYolu { get; set; }
    public List<string> Uzmanliklar { get; set; } = new();
    public List<HizmetKartViewModel> Hizmetler { get; set; } = new();
    public List<VeterinerMusaitlikSatirViewModel> Musaitlikler { get; set; } = new();
}

public class GaleriFotoViewModel
{
    public int Id { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string GorselYolu { get; set; } = string.Empty;
}

public class BlogDetayViewModel
{
    public int Id { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Ozet { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;
    public string? GorselYolu { get; set; }
    public DateTime YayinTarihi { get; set; }
}

public class SssSatirViewModel
{
    public int Id { get; set; }
    public string Soru { get; set; } = string.Empty;
    public string Cevap { get; set; } = string.Empty;
    public int Sira { get; set; }
}
