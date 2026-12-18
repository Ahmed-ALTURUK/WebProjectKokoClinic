namespace Koko.Web.Services;

/// <summary>
/// SMTP ayarları (şifre appsettings.json yerine dotnet user-secrets içinde tutulur).
/// </summary>
public class SmtpAyarlari
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string FromEmail { get; set; } = "noreply@kokoveteriner.local";
    public string FromName { get; set; } = "KOKO Veteriner Kliniği";
    public string? UserName { get; set; }
    public string? Password { get; set; }
}

/// <summary>
/// E-posta gönderimi için servis arayüzü (şifre sıfırlama vb.).
/// </summary>
public interface IEpostaGonderici
{
    bool SmtpYapilandirildiMi { get; }
    Task GonderAsync(string aliciEposta, string konu, string htmlIcerik, CancellationToken ct = default);
}
