using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels;
using Koko.Web.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

// Enforces role and relationship rules for vaccine records:
// - Admin: full CRUD on any pet.
// - Veteriner: full CRUD ONLY on pets that have at least one appointment with that vet.
// - Uye (owner): read-only access to own pets' vaccines.
public class AsiKaydiService : IAsiKaydiService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public AsiKaydiService(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<AsiKaydiListeItemViewModel>> ListeleYonetimAsync(int? hayvanId, string? arama, int sayfa, int sayfaBoyutu = 15)
    {
        sayfa = Math.Max(1, sayfa);
        var today = DateOnly.FromDateTime(DateTime.Today);

        var query = _db.AsiKayitlari.AsNoTracking();

        if (_currentUser.IsAdmin)
        {
            // Admin sees all vaccine records.
        }
        else if (_currentUser.IsVeteriner)
        {
            var vetId = await _currentUser.GetVeterinerIdAsync();
            if (!vetId.HasValue)
            {
                return new PagedResult<AsiKaydiListeItemViewModel> { Page = sayfa, PageSize = sayfaBoyutu };
            }

            // Vet sees ONLY vaccines of pets that have >= 1 appointment with this vet.
            query = query.Where(a => a.EvcilHayvan!.Randevular.Any(r => r.VeterinerId == vetId.Value));
        }
        else
        {
            return new PagedResult<AsiKaydiListeItemViewModel> { Page = sayfa, PageSize = sayfaBoyutu };
        }

        if (hayvanId.HasValue)
        {
            query = query.Where(a => a.EvcilHayvanId == hayvanId.Value);
        }

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(a => a.AsiAdi.Contains(term) || a.EvcilHayvan!.Ad.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.YapildigiTarih)
            .ThenByDescending(a => a.Id)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(a => new AsiKaydiListeItemViewModel
            {
                Id = a.Id,
                EvcilHayvanId = a.EvcilHayvanId,
                EvcilHayvanAd = a.EvcilHayvan!.Ad,
                SahipAdSoyad = a.EvcilHayvan.Sahip!.AdSoyad,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                VeterinerAdSoyad = a.Veteriner != null ? a.Veteriner.AdSoyad : null,
                Notlar = a.Notlar,
                YaklasanMi = a.SonrakiDozTarihi != null && a.SonrakiDozTarihi >= today
            })
            .ToListAsync();

        return new PagedResult<AsiKaydiListeItemViewModel>
        {
            Items = items,
            Page = sayfa,
            PageSize = sayfaBoyutu,
            TotalCount = total,
            Search = arama?.Trim()
        };
    }

    public async Task<AsiKaydiListeItemViewModel?> GetYonetimDetayAsync(int id)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var item = await _db.AsiKayitlari
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AsiKaydiListeItemViewModel
            {
                Id = a.Id,
                EvcilHayvanId = a.EvcilHayvanId,
                EvcilHayvanAd = a.EvcilHayvan!.Ad,
                SahipAdSoyad = a.EvcilHayvan.Sahip!.AdSoyad,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                VeterinerAdSoyad = a.Veteriner != null ? a.Veteriner.AdSoyad : null,
                Notlar = a.Notlar,
                YaklasanMi = a.SonrakiDozTarihi != null && a.SonrakiDozTarihi >= today
            })
            .FirstOrDefaultAsync();

        if (item == null || !await CanManagePetAsync(item.EvcilHayvanId))
        {
            return null;
        }

        return item;
    }

    public async Task<AsiKaydiFormViewModel> GetCreateFormAsync(int? hayvanId = null)
    {
        var form = new AsiKaydiFormViewModel();
        if (hayvanId.HasValue) form.EvcilHayvanId = hayvanId.Value;
        await PopulateSeceneklerAsync(form);
        return form;
    }

    public async Task<AsiKaydiFormViewModel?> GetEditFormAsync(int id)
    {
        var form = await _db.AsiKayitlari
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AsiKaydiFormViewModel
            {
                Id = a.Id,
                EvcilHayvanId = a.EvcilHayvanId,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                VeterinerId = a.VeterinerId,
                Notlar = a.Notlar
            })
            .FirstOrDefaultAsync();

        if (form == null || !await CanManagePetAsync(form.EvcilHayvanId))
        {
            return null;
        }

        await PopulateSeceneklerAsync(form);
        return form;
    }

    public async Task PopulateSeceneklerAsync(AsiKaydiFormViewModel form)
    {
        if (_currentUser.IsAdmin)
        {
            form.Hayvanlar = await _db.EvcilHayvanlar.AsNoTracking()
                .OrderBy(p => p.Ad)
                .Select(p => new SecimItemViewModel { Id = p.Id, Ad = $"{p.Ad} ({p.Sahip!.AdSoyad})" })
                .ToListAsync();

            form.Veterinerler = await _db.Veterinerler.AsNoTracking()
                .OrderBy(v => v.AdSoyad)
                .Select(v => new SecimItemViewModel { Id = v.Id, Ad = v.AdSoyad })
                .ToListAsync();
        }
        else if (_currentUser.IsVeteriner)
        {
            var vetId = await _currentUser.GetVeterinerIdAsync();
            if (vetId.HasValue)
            {
                form.Hayvanlar = await _db.EvcilHayvanlar.AsNoTracking()
                    .Where(p => p.Randevular.Any(r => r.VeterinerId == vetId.Value))
                    .OrderBy(p => p.Ad)
                    .Select(p => new SecimItemViewModel { Id = p.Id, Ad = $"{p.Ad} ({p.Sahip!.AdSoyad})" })
                    .ToListAsync();
            }
        }
    }

    public async Task<Result<int>> OlusturAsync(AsiKaydiFormViewModel form)
    {
        if (!await CanManagePetAsync(form.EvcilHayvanId))
        {
            return Result<int>.Basarisiz(AsiHata.Bulunamadi);
        }

        var error = ValidateDatesAndText(form);
        if (error != null)
        {
            return Result<int>.Basarisiz(error.Value);
        }

        int? vetId = form.VeterinerId;
        if (_currentUser.IsVeteriner && !_currentUser.IsAdmin)
        {
            vetId = await _currentUser.GetVeterinerIdAsync();
        }

        var entity = new AsiKaydi
        {
            EvcilHayvanId = form.EvcilHayvanId,
            AsiAdi = form.AsiAdi.Trim(),
            YapildigiTarih = form.YapildigiTarih,
            SonrakiDozTarihi = form.SonrakiDozTarihi,
            VeterinerId = vetId,
            Notlar = string.IsNullOrWhiteSpace(form.Notlar) ? null : form.Notlar.Trim()
        };

        _db.AsiKayitlari.Add(entity);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(entity.Id);
    }

    public async Task<Result> GuncelleAsync(int id, AsiKaydiFormViewModel form)
    {
        var entity = await _db.AsiKayitlari.FindAsync(id);
        if (entity == null || !await CanManagePetAsync(entity.EvcilHayvanId) || !await CanManagePetAsync(form.EvcilHayvanId))
        {
            return Result.Basarisiz(AsiHata.Bulunamadi);
        }

        var error = ValidateDatesAndText(form);
        if (error != null)
        {
            return Result.Basarisiz(error.Value);
        }

        entity.EvcilHayvanId = form.EvcilHayvanId;
        entity.AsiAdi = form.AsiAdi.Trim();
        entity.YapildigiTarih = form.YapildigiTarih;
        entity.SonrakiDozTarihi = form.SonrakiDozTarihi;
        entity.Notlar = string.IsNullOrWhiteSpace(form.Notlar) ? null : form.Notlar.Trim();
        if (_currentUser.IsAdmin)
        {
            entity.VeterinerId = form.VeterinerId;
        }

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> SilAsync(int id)
    {
        var entity = await _db.AsiKayitlari.FindAsync(id);
        if (entity == null || !await CanManagePetAsync(entity.EvcilHayvanId))
        {
            return Result.Basarisiz(AsiHata.Bulunamadi);
        }

        _db.AsiKayitlari.Remove(entity);
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<List<AsiKaydiSatirViewModel>?> GetHayvanAsilariAsync(int evcilHayvanId)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return null;
        }

        var allowed = await CanManagePetAsync(evcilHayvanId);
        if (!allowed && !string.IsNullOrEmpty(_currentUser.UserId))
        {
            // Owner read-only check
            allowed = await _db.EvcilHayvanlar.AsNoTracking()
                .AnyAsync(p => p.Id == evcilHayvanId && p.SahipId == _currentUser.UserId);
        }

        if (!allowed)
        {
            return null;
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        return await _db.AsiKayitlari
            .AsNoTracking()
            .Where(a => a.EvcilHayvanId == evcilHayvanId)
            .OrderByDescending(a => a.YapildigiTarih)
            .Select(a => new AsiKaydiSatirViewModel
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                VeterinerAdSoyad = a.Veteriner != null ? a.Veteriner.AdSoyad : null,
                Notlar = a.Notlar,
                YaklasanMi = a.SonrakiDozTarihi != null && a.SonrakiDozTarihi >= today
            })
            .ToListAsync();
    }

    private async Task<bool> CanManagePetAsync(int evcilHayvanId)
    {
        if (_currentUser.IsAdmin)
        {
            return await _db.EvcilHayvanlar.AsNoTracking().AnyAsync(p => p.Id == evcilHayvanId);
        }

        if (_currentUser.IsVeteriner)
        {
            var vetId = await _currentUser.GetVeterinerIdAsync();
            if (!vetId.HasValue) return false;

            // Vet can manage vaccines ONLY for pets that have at least one appointment with them.
            return await _db.Randevular.AsNoTracking()
                .AnyAsync(r => r.EvcilHayvanId == evcilHayvanId && r.VeterinerId == vetId.Value);
        }

        return false;
    }

    private static AsiHata? ValidateDatesAndText(AsiKaydiFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.AsiAdi) || form.AsiAdi.Trim().Length > 150)
        {
            return AsiHata.GecersizVeri;
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (form.YapildigiTarih > today)
        {
            return AsiHata.GelecekYapildigiTarih;
        }

        if (form.SonrakiDozTarihi.HasValue && form.SonrakiDozTarihi.Value <= form.YapildigiTarih)
        {
            return AsiHata.SonrakiDozOnceOlamaz;
        }

        return null;
    }
}
