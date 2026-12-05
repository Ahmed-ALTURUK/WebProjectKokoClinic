using System.ComponentModel.DataAnnotations;
using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels;

namespace Koko.Web.Services;

public class IletisimService : IIletisimService
{
    private readonly AppDbContext _db;

    public IletisimService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result> GonderAsync(IletisimFormViewModel form)
    {
        var adSoyad = form.AdSoyad?.Trim() ?? string.Empty;
        var eposta = form.Eposta?.Trim() ?? string.Empty;
        var konu = form.Konu?.Trim() ?? string.Empty;
        var mesaj = form.Mesaj?.Trim() ?? string.Empty;

        // Server-side validation (in addition to DataAnnotations in MVC)
        if (string.IsNullOrWhiteSpace(adSoyad) || adSoyad.Length > 100 ||
            string.IsNullOrWhiteSpace(eposta) || eposta.Length > 150 || !new EmailAddressAttribute().IsValid(eposta) ||
            string.IsNullOrWhiteSpace(konu) || konu.Length > 200 ||
            string.IsNullOrWhiteSpace(mesaj) || mesaj.Length > 2000)
        {
            return Result.Basarisiz(IletisimHata.GecersizVeri);
        }

        _db.IletisimMesajlari.Add(new IletisimMesaji
        {
            AdSoyad = adSoyad,
            Eposta = eposta,
            Konu = konu,
            Mesaj = mesaj,
            Tarih = DateTime.Now,
            OkunduMu = false
        });

        await _db.SaveChangesAsync();
        return Result.Basari();
    }
}
