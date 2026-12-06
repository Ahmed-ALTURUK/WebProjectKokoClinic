namespace Koko.Web.ViewModels;

public class ErisimAnahtariItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Onek { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? SonKullanimTarihi { get; set; }
    public bool IptalMi { get; set; }
}

// Returned ONCE immediately after token creation; plain token is never stored in DB.
public class YeniErisimAnahtariViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Onek { get; set; } = string.Empty;
    public string AcikAnahtar { get; set; } = string.Empty;
}
