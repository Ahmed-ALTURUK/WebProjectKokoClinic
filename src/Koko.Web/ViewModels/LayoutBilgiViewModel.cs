namespace Koko.Web.ViewModels;

public class HizmetKisaViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
}

public class LayoutBilgiViewModel
{
    public string Ad { get; set; } = "KOKO Veteriner Kliniği";
    public string Adres { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string AcilTelefon { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public List<HizmetKisaViewModel> Hizmetler { get; set; } = new();
}
