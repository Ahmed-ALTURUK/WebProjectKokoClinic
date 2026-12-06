using Koko.Web.Data;
using Koko.Web.Dtos;
using Koko.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class RaporService : IRaporService
{
    private readonly AppDbContext _db;

    public RaporService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<VeterinerApiDto>> ListeleVeterinerlerAsync(string? uzmanlik = null, int? hizmetId = null)
    {
        var query = _db.Veterinerler
            .AsNoTracking()
            .Where(v => v.AktifMi);

        if (!string.IsNullOrWhiteSpace(uzmanlik))
        {
            var term = uzmanlik.Trim().ToLower();
            query = query.Where(v => v.UzmanlikAlanlari.Any(u => u.Ad.ToLower().Contains(term)));
        }

        if (hizmetId.HasValue)
        {
            query = query.Where(v => v.Hizmetler.Any(h => h.Id == hizmetId.Value && h.AktifMi));
        }

        return await query
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerApiDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan,
                Biyografi = v.Biyografi,
                FotografYolu = v.FotografYolu,
                UzmanlikAlanlari = v.UzmanlikAlanlari
                    .OrderBy(u => u.Ad)
                    .Select(u => u.Ad)
                    .ToList(),
                Hizmetler = v.Hizmetler
                    .Where(h => h.AktifMi)
                    .OrderBy(h => h.Ad)
                    .Select(h => new HizmetOzetApiDto
                    {
                        Id = h.Id,
                        Ad = h.Ad,
                        SureDakika = h.SureDakika,
                        Ucret = h.Ucret
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<bool> HizmetAktifMiAsync(int hizmetId)
    {
        return await _db.Hizmetler
            .AsNoTracking()
            .AnyAsync(h => h.Id == hizmetId && h.AktifMi);
    }

    // Revenue and appointment counts include ONLY Onaylandi and Tamamlandi appointments.
    public async Task<HizmetRaporuApiDto> GetHizmetRaporuAsync(DateOnly? baslangic = null, DateOnly? bitis = null)
    {
        var query = _db.Randevular
            .AsNoTracking()
            .Where(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi);

        if (baslangic.HasValue)
        {
            var basDt = baslangic.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(r => r.Baslangic >= basDt);
        }

        if (bitis.HasValue)
        {
            var bitDt = bitis.Value.ToDateTime(TimeOnly.MinValue).AddDays(1);
            query = query.Where(r => r.Baslangic < bitDt);
        }

        // Materialize minimal projection first so decimal Sum works identically on both SQL Server and SQLite.
        var rows = await query
            .Select(r => new { r.HizmetId, HizmetAd = r.Hizmet!.Ad, r.Ucret })
            .ToListAsync();

        var grouped = rows
            .GroupBy(r => new { r.HizmetId, r.HizmetAd })
            .Select(g => new HizmetRaporSatirDto
            {
                HizmetId = g.Key.HizmetId,
                HizmetAd = g.Key.HizmetAd,
                RandevuSayisi = g.Count(),
                Ciro = g.Sum(x => x.Ucret)
            })
            .OrderByDescending(x => x.Ciro)
            .ThenBy(x => x.HizmetAd)
            .ToList();

        return new HizmetRaporuApiDto
        {
            Baslangic = baslangic,
            Bitis = bitis,
            ToplamRandevu = grouped.Sum(x => x.RandevuSayisi),
            ToplamCiro = grouped.Sum(x => x.Ciro),
            Hizmetler = grouped
        };
    }
}
