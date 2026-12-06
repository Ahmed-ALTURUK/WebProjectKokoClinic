using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class HizmetYonetimService : IHizmetYonetimService
{
    private readonly AppDbContext _db;

    public HizmetYonetimService(AppDbContext db) => _db = db;

    public async Task<PagedResult<HizmetListeItemViewModel>> ListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.Hizmetler.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(h => h.Ad.Contains(term) || h.Aciklama.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(h => h.AktifMi)
            .ThenBy(h => h.Ad)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(h => new HizmetListeItemViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                IkonAdi = h.IkonAdi,
                AktifMi = h.AktifMi,
                RandevuSayisi = h.Randevular.Count
            })
            .ToListAsync();

        return new PagedResult<HizmetListeItemViewModel>
        {
            Items = items,
            Page = sayfa,
            PageSize = sayfaBoyutu,
            TotalCount = total,
            Search = arama?.Trim()
        };
    }

    public async Task<HizmetDetayAdminViewModel?> GetDetayAsync(int id)
    {
        return await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HizmetDetayAdminViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                Aciklama = h.Aciklama,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                IkonAdi = h.IkonAdi,
                AktifMi = h.AktifMi,
                RandevuSayisi = h.Randevular.Count,
                Veterinerler = h.Veterinerler.OrderBy(v => v.AdSoyad).Select(v => v.AdSoyad).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<HizmetFormViewModel?> GetFormAsync(int id)
    {
        return await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HizmetFormViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                Aciklama = h.Aciklama,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                IkonAdi = h.IkonAdi,
                AktifMi = h.AktifMi
            })
            .FirstOrDefaultAsync();
    }

    public async Task<Result<int>> OlusturAsync(HizmetFormViewModel form)
    {
        if (!IsValidHizmet(form))
        {
            return Result<int>.Basarisiz(YonetimHata.GecersizVeri);
        }

        var entity = new Hizmet
        {
            Ad = form.Ad.Trim(),
            Aciklama = form.Aciklama.Trim(),
            SureDakika = form.SureDakika,
            Ucret = form.Ucret,
            IkonAdi = form.IkonAdi.Trim(),
            AktifMi = form.AktifMi
        };

        _db.Hizmetler.Add(entity);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(entity.Id);
    }

    public async Task<Result> GuncelleAsync(int id, HizmetFormViewModel form)
    {
        if (!IsValidHizmet(form))
        {
            return Result.Basarisiz(YonetimHata.GecersizVeri);
        }

        var entity = await _db.Hizmetler.FindAsync(id);
        if (entity == null)
        {
            return Result.Basarisiz(YonetimHata.Bulunamadi);
        }

        entity.Ad = form.Ad.Trim();
        entity.Aciklama = form.Aciklama.Trim();
        entity.SureDakika = form.SureDakika;
        entity.Ucret = form.Ucret;
        entity.IkonAdi = form.IkonAdi.Trim();
        entity.AktifMi = form.AktifMi;

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result<bool>> SilVeyaPasifYapAsync(int id)
    {
        var entity = await _db.Hizmetler.FindAsync(id);
        if (entity == null)
        {
            return Result<bool>.Basarisiz(YonetimHata.Bulunamadi);
        }

        // Rule 9: Hizmet with appointment history is deactivated instead of hard-deleted.
        var hasAppointments = await _db.Randevular.AnyAsync(r => r.HizmetId == id);
        if (hasAppointments)
        {
            entity.AktifMi = false;
            await _db.SaveChangesAsync();
            return Result<bool>.Basari(false);
        }

        _db.Hizmetler.Remove(entity);
        await _db.SaveChangesAsync();
        return Result<bool>.Basari(true);
    }

    private static bool IsValidHizmet(HizmetFormViewModel form) =>
        !string.IsNullOrWhiteSpace(form.Ad) && form.Ad.Trim().Length <= 100 &&
        !string.IsNullOrWhiteSpace(form.Aciklama) && form.Aciklama.Trim().Length <= 1000 &&
        !string.IsNullOrWhiteSpace(form.IkonAdi) && form.IkonAdi.Trim().Length <= 50 &&
        form.SureDakika is >= 5 and <= 480 &&
        form.Ucret >= 0m;
}

public class UzmanlikYonetimService : IUzmanlikYonetimService
{
    private readonly AppDbContext _db;

    public UzmanlikYonetimService(AppDbContext db) => _db = db;

    public async Task<PagedResult<UzmanlikListeItemViewModel>> ListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.UzmanlikAlanlari.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(u => u.Ad.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(u => u.Ad)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(u => new UzmanlikListeItemViewModel
            {
                Id = u.Id,
                Ad = u.Ad,
                VeterinerSayisi = u.Veterinerler.Count
            })
            .ToListAsync();

        return new PagedResult<UzmanlikListeItemViewModel>
        {
            Items = items,
            Page = sayfa,
            PageSize = sayfaBoyutu,
            TotalCount = total,
            Search = arama?.Trim()
        };
    }

    public async Task<UzmanlikDetayAdminViewModel?> GetDetayAsync(int id)
    {
        return await _db.UzmanlikAlanlari
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UzmanlikDetayAdminViewModel
            {
                Id = u.Id,
                Ad = u.Ad,
                VeterinerSayisi = u.Veterinerler.Count,
                Veterinerler = u.Veterinerler.OrderBy(v => v.AdSoyad).Select(v => v.AdSoyad).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UzmanlikFormViewModel?> GetFormAsync(int id)
    {
        return await _db.UzmanlikAlanlari
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UzmanlikFormViewModel { Id = u.Id, Ad = u.Ad })
            .FirstOrDefaultAsync();
    }

    public async Task<Result<int>> OlusturAsync(UzmanlikFormViewModel form)
    {
        var ad = form.Ad?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(ad) || ad.Length > 100)
        {
            return Result<int>.Basarisiz(YonetimHata.GecersizVeri);
        }

        var exists = await _db.UzmanlikAlanlari.AnyAsync(u => u.Ad.ToLower() == ad.ToLower());
        if (exists)
        {
            return Result<int>.Basarisiz(YonetimHata.AyniAdMevcut);
        }

        var entity = new UzmanlikAlani { Ad = ad };
        _db.UzmanlikAlanlari.Add(entity);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(entity.Id);
    }

    public async Task<Result> GuncelleAsync(int id, UzmanlikFormViewModel form)
    {
        var ad = form.Ad?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(ad) || ad.Length > 100)
        {
            return Result.Basarisiz(YonetimHata.GecersizVeri);
        }

        var entity = await _db.UzmanlikAlanlari.FindAsync(id);
        if (entity == null)
        {
            return Result.Basarisiz(YonetimHata.Bulunamadi);
        }

        var duplicate = await _db.UzmanlikAlanlari.AnyAsync(u => u.Id != id && u.Ad.ToLower() == ad.ToLower());
        if (duplicate)
        {
            return Result.Basarisiz(YonetimHata.AyniAdMevcut);
        }

        entity.Ad = ad;
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> SilAsync(int id)
    {
        var entity = await _db.UzmanlikAlanlari.FindAsync(id);
        if (entity == null)
        {
            return Result.Basarisiz(YonetimHata.Bulunamadi);
        }

        _db.UzmanlikAlanlari.Remove(entity);
        await _db.SaveChangesAsync();
        return Result.Basari();
    }
}

public class KlinikAyarService : IKlinikAyarService
{
    private readonly AppDbContext _db;

    public KlinikAyarService(AppDbContext db) => _db = db;

    public async Task<List<CalismaSaatiEditItemViewModel>> GetCalismaSaatleriAsync()
    {
        var rows = await _db.KlinikCalismaSaatleri
            .AsNoTracking()
            .Select(s => new CalismaSaatiEditItemViewModel
            {
                Id = s.Id,
                Gun = s.Gun,
                AcilisSaati = s.AcilisSaati,
                KapanisSaati = s.KapanisSaati,
                KapaliMi = s.KapaliMi
            })
            .ToListAsync();

        return rows.OrderBy(r => ((int)r.Gun + 6) % 7).ToList();
    }

    public async Task<Result> GuncelleCalismaSaatleriAsync(List<CalismaSaatiEditItemViewModel> saatler)
    {
        if (saatler == null || saatler.Count == 0)
        {
            return Result.Basarisiz(YonetimHata.GecersizVeri);
        }

        foreach (var item in saatler)
        {
            if (!item.KapaliMi && item.AcilisSaati >= item.KapanisSaati)
            {
                return Result.Basarisiz(YonetimHata.GecersizSaatAraligi);
            }
        }

        var existing = await _db.KlinikCalismaSaatleri.ToDictionaryAsync(s => s.Gun);
        foreach (var item in saatler)
        {
            if (existing.TryGetValue(item.Gun, out var row))
            {
                row.AcilisSaati = item.KapaliMi ? new TimeOnly(0, 0) : item.AcilisSaati;
                row.KapanisSaati = item.KapaliMi ? new TimeOnly(0, 0) : item.KapanisSaati;
                row.KapaliMi = item.KapaliMi;
            }
        }

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<KlinikBilgiFormViewModel> GetKlinikBilgiAsync()
    {
        return await _db.KlinikBilgiler
            .AsNoTracking()
            .Select(k => new KlinikBilgiFormViewModel
            {
                Id = k.Id,
                Ad = k.Ad,
                Adres = k.Adres,
                Telefon = k.Telefon,
                AcilTelefon = k.AcilTelefon,
                Eposta = k.Eposta,
                HakkimizdaMetni = k.HakkimizdaMetni
            })
            .FirstOrDefaultAsync() ?? new KlinikBilgiFormViewModel();
    }

    public async Task<Result> GuncelleKlinikBilgiAsync(KlinikBilgiFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Ad) || string.IsNullOrWhiteSpace(form.Adres) ||
            string.IsNullOrWhiteSpace(form.Telefon) || string.IsNullOrWhiteSpace(form.AcilTelefon) ||
            string.IsNullOrWhiteSpace(form.Eposta) || string.IsNullOrWhiteSpace(form.HakkimizdaMetni))
        {
            return Result.Basarisiz(YonetimHata.GecersizVeri);
        }

        var entity = await _db.KlinikBilgiler.FirstOrDefaultAsync();
        if (entity == null)
        {
            entity = new KlinikBilgi();
            _db.KlinikBilgiler.Add(entity);
        }

        entity.Ad = form.Ad.Trim();
        entity.Adres = form.Adres.Trim();
        entity.Telefon = form.Telefon.Trim();
        entity.AcilTelefon = form.AcilTelefon.Trim();
        entity.Eposta = form.Eposta.Trim();
        entity.HakkimizdaMetni = form.HakkimizdaMetni.Trim();

        await _db.SaveChangesAsync();
        return Result.Basari();
    }
}
