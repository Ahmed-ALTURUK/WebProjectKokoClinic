using System.ComponentModel;
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using Koko.Web.Dtos;
using Koko.Web.Localization;
using Koko.Web.Services;
using Microsoft.Extensions.Localization;
using ModelContextProtocol.Server;

namespace Koko.Web.Mcp;

// Thin MCP tool layer exposed at /mcp. Every tool delegates to the SAME services as MVC and REST API.
[McpServerToolType]
public class KokoMcpTools
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

    private readonly IRandevuService _randevuService;
    private readonly IEvcilHayvanService _hayvanService;
    private readonly IAsiKaydiService _asiService;
    private readonly IKlinikOkumaService _klinikService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public KokoMcpTools(
        IRandevuService randevuService,
        IEvcilHayvanService hayvanService,
        IAsiKaydiService asiService,
        IKlinikOkumaService klinikService,
        IStringLocalizer<SharedResource> localizer)
    {
        _randevuService = randevuService;
        _hayvanService = hayvanService;
        _asiService = asiService;
        _klinikService = klinikService;
        _localizer = localizer;
    }

    [McpServerTool(Name = "hizmetleri_listele")]
    [Description("KOKO Veteriner Kliniğinde sunulan aktif hizmetleri (id, ad, süre ve ücret) listeler.")]
    public async Task<string> HizmetleriListeleAsync()
    {
        var liste = await _klinikService.GetHizmetlerAsync();
        var data = liste.Hizmetler.Select(h => new
        {
            id = h.Id,
            ad = h.Ad,
            sureDakika = h.SureDakika,
            ucret = h.Ucret
        });

        return JsonSerializer.Serialize(data, JsonOptions);
    }

    [McpServerTool(Name = "hayvanlarim")]
    [Description("Giriş yapan kullanıcının (çağıran üyenin) kayıtlı evcil hayvanlarını listeler.")]
    public async Task<string> HayvanlarimAsync()
    {
        var hayvanlar = await _hayvanService.ListeleBenimAsync();
        if (hayvanlar.Count == 0)
        {
            return "Kayıtlı evcil hayvanınız bulunamadı.";
        }

        var data = hayvanlar.Select(h => new
        {
            id = h.Id,
            ad = h.Ad,
            tur = h.Tur.ToString(),
            irk = h.Irk,
            dogumTarihi = h.DogumTarihi.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            kilo = h.Kilo
        });

        return JsonSerializer.Serialize(data, JsonOptions);
    }

    [McpServerTool(Name = "uygun_saatler")]
    [Description("Belirli bir hizmet ve tarih (yyyy-MM-dd) için uygun veteriner hekimleri ve 15 dakikalık boş randevu saatlerini döndürür.")]
    public async Task<string> UygunSaatlerAsync(
        [Description("Hizmet kimliği (hizmetleri_listele aracından alınabilir)")] int hizmetId,
        [Description("Tarih (yyyy-MM-dd biçiminde, örn: 2027-01-12)")] string tarih)
    {
        if (!DateOnly.TryParseExact(tarih?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            return "Geçersiz tarih biçimi. Lütfen yyyy-MM-dd biçiminde bir tarih girin (örn: 2027-01-12).";
        }

        var hekimler = await _randevuService.GetUygunSaatlerAsync(hizmetId, parsedDate);
        if (hekimler.Count == 0)
        {
            return $"{parsedDate:yyyy-MM-dd} tarihinde bu hizmet için uygun veteriner veya boş saat bulunamadı.";
        }

        var data = hekimler.Select(h => new
        {
            veterinerId = h.VeterinerId,
            adSoyad = h.AdSoyad,
            unvan = h.Unvan,
            saatler = h.Saatler.Select(s => s.ToString("HH:mm", CultureInfo.InvariantCulture)).ToList()
        });

        return JsonSerializer.Serialize(data, JsonOptions);
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Çağıran kullanıcının belirtilen addaki evcil hayvanının geçmiş ve yaklaşan aşı takvimini döndürür.")]
    public async Task<string> AsiTakvimiAsync(
        [Description("Evcil hayvanın adı (büyük/küçük harf duyarsız)")] string hayvanAdi)
    {
        var pet = await FindCallersPetByNameAsync(hayvanAdi);
        if (pet == null)
        {
            return $"'{hayvanAdi}' adında evcil hayvanınız bulunamadı.";
        }

        var asilar = await _asiService.GetHayvanAsilariAsync(pet.Id);
        if (asilar == null)
        {
            return $"'{hayvanAdi}' adında evcil hayvanınız bulunamadı.";
        }

        var payload = new
        {
            evcilHayvanId = pet.Id,
            evcilHayvanAd = pet.Ad,
            gecmis = asilar.Select(a => new
            {
                asiAdi = a.AsiAdi,
                yapildigiTarih = a.YapildigiTarih.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                sonrakiDozTarihi = a.SonrakiDozTarihi?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                veteriner = a.VeterinerAdSoyad,
                notlar = a.Notlar
            }).ToList(),
            yaklasan = asilar
                .Where(a => a.YaklasanMi)
                .OrderBy(a => a.SonrakiDozTarihi)
                .Select(a => new
                {
                    asiAdi = a.AsiAdi,
                    sonrakiDozTarihi = a.SonrakiDozTarihi?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    veteriner = a.VeterinerAdSoyad
                }).ToList()
        };

        return JsonSerializer.Serialize(payload, JsonOptions);
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Çağıran kullanıcının evcil hayvanı için Bekliyor durumunda yeni bir randevu oluşturur. Çakışma veya kural ihlalinde Türkçe nedenini döndürür.")]
    public async Task<string> RandevuOlusturAsync(
        [Description("Evcil hayvanın adı")] string hayvanAdi,
        [Description("Hizmet kimliği (hizmetleri_listele aracından alınabilir)")] int hizmetId,
        [Description("Veteriner hekim kimliği (uygun_saatler aracından alınabilir)")] int veterinerId,
        [Description("Randevu başlangıç tarih ve saati (yyyy-MM-ddTHH:mm biçiminde, örn: 2027-01-12T10:00)")] string tarihSaat,
        [Description("İsteğe bağlı sahip notu")] string? sahipNotu = null)
    {
        var pet = await FindCallersPetByNameAsync(hayvanAdi);
        if (pet == null)
        {
            return $"'{hayvanAdi}' adında evcil hayvanınız bulunamadı.";
        }

        var formats = new[] { "yyyy-MM-ddTHH:mm", "yyyy-MM-dd HH:mm", "yyyy-MM-ddTHH:mm:ss" };
        if (!DateTime.TryParseExact(tarihSaat?.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var baslangic))
        {
            return "Geçersiz tarih/saat biçimi. Lütfen yyyy-MM-ddTHH:mm biçiminde girin (örn: 2027-01-12T10:00).";
        }

        var res = await _randevuService.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = pet.Id,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            Baslangic = baslangic,
            SahipNotu = sahipNotu
        });

        if (!res.BasariliMi)
        {
            var reason = res.Hata!.ToDisplayName(_localizer);
            return $"Randevu oluşturulamadı ({res.Hata}): {reason}";
        }

        var detay = await _randevuService.GetRandevuDetayYetkiliAsync(res.Deger);
        return JsonSerializer.Serialize(new
        {
            basarili = true,
            mesaj = "Randevunuz oluşturuldu ve veteriner onayı bekliyor.",
            randevu = detay
        }, JsonOptions);
    }

    private async Task<ViewModels.EvcilHayvanKartViewModel?> FindCallersPetByNameAsync(string hayvanAdi)
    {
        var aranan = hayvanAdi?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(aranan))
        {
            return null;
        }

        // Only searches the caller's own pets via IEvcilHayvanService.
        var benimHayvanlar = await _hayvanService.ListeleBenimAsync();
        return benimHayvanlar.FirstOrDefault(h =>
            string.Equals(h.Ad, aranan, StringComparison.OrdinalIgnoreCase) ||
            TrCulture.CompareInfo.Compare(h.Ad, aranan, CompareOptions.IgnoreCase) == 0);
    }
}
