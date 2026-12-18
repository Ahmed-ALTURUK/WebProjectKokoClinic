using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;

namespace Koko.Web.Services;

/// <summary>
/// Smtp:Host ayarlıysa gerçek SMTP üzerinden HTML e-posta gönderir;
/// ayarlı değilse (yerel geliştirme) bağlantıyı loga yazar ve hata fırlatmaz.
/// </summary>
public class SmtpEpostaGonderici : IEpostaGonderici
{
    private readonly SmtpAyarlari _ayarlar;
    private readonly ILogger<SmtpEpostaGonderici> _logger;

    public SmtpEpostaGonderici(IOptions<SmtpAyarlari> ayarlar, ILogger<SmtpEpostaGonderici> logger)
    {
        _ayarlar = ayarlar.Value;
        _logger = logger;
    }

    public bool SmtpYapilandirildiMi => !string.IsNullOrWhiteSpace(_ayarlar.Host);

    public async Task GonderAsync(string aliciEposta, string konu, string htmlIcerik, CancellationToken ct = default)
    {
        if (!SmtpYapilandirildiMi)
        {
            _logger.LogInformation(
                "SMTP yapılandırılmadı; e-posta yalnızca günlüğe yazıldı. Alıcı: {Alici}, Konu: {Konu}",
                aliciEposta, konu);
            return;
        }

        using var mesaj = new MailMessage
        {
            From = new MailAddress(_ayarlar.FromEmail, _ayarlar.FromName, Encoding.UTF8),
            Subject = konu,
            SubjectEncoding = Encoding.UTF8,
            Body = htmlIcerik,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };
        mesaj.To.Add(aliciEposta);

        using var istemci = new SmtpClient(_ayarlar.Host, _ayarlar.Port)
        {
            EnableSsl = _ayarlar.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        if (!string.IsNullOrWhiteSpace(_ayarlar.UserName))
        {
            istemci.UseDefaultCredentials = false;
            istemci.Credentials = new NetworkCredential(_ayarlar.UserName, _ayarlar.Password);
        }

        await istemci.SendMailAsync(mesaj, ct);
        _logger.LogInformation("E-posta gönderildi. Alıcı: {Alici}, Konu: {Konu}", aliciEposta, konu);
    }
}
