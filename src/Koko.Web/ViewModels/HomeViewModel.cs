namespace Koko.Web.ViewModels;

public class HizmetKartViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string IkonAdi { get; set; } = "paw";
}

public class VeterinerKartViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string? FotografYolu { get; set; }
    public List<string> Uzmanliklar { get; set; } = new();
}

public class MusteriYorumKartViewModel
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Yorum { get; set; } = string.Empty;
    public int Puan { get; set; }
}

public class BlogKartViewModel
{
    public int Id { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Ozet { get; set; } = string.Empty;
    public string? GorselYolu { get; set; }
    public DateTime YayinTarihi { get; set; }
}

public class HomeViewModel
{
    public List<HizmetKartViewModel> Hizmetler { get; set; } = new();
    public List<VeterinerKartViewModel> Veterinerler { get; set; } = new();
    public List<MusteriYorumKartViewModel> Yorumlar { get; set; } = new();
    public List<BlogKartViewModel> SonBlogYazilari { get; set; } = new();
    public DateOnly VarsayilanTarih { get; set; }
}
