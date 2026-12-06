using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class MuayeneNotuService : IMuayeneNotuService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _timeProvider;

    public MuayeneNotuService(AppDbContext db, ICurrentUser currentUser, TimeProvider? timeProvider = null)
    {
        _db = db;
        _currentUser = currentUser;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task<Result<MuayeneNotuFormViewModel>> GetFormForRandevuAsync(int randevuId)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.IsVeteriner)
        {
            return Result<MuayeneNotuFormViewModel>.Basarisiz(MuayeneNotuHata.Yetkisiz);
        }

        var vetId = await _currentUser.GetVeterinerIdAsync();
        if (!vetId.HasValue)
        {
            return Result<MuayeneNotuFormViewModel>.Basarisiz(MuayeneNotuHata.Yetkisiz);
        }

        var randevu = await _db.Randevular
            .AsNoTracking()
            .Where(r => r.Id == randevuId && r.VeterinerId == vetId.Value)
            .Select(r => new
            {
                r.Id,
                r.Durum,
                r.Baslangic,
                EvcilHayvanAd = r.EvcilHayvan!.Ad,
                HizmetAd = r.Hizmet!.Ad,
                Not = r.MuayeneNotu != null ? new
                {
                    r.MuayeneNotu.Bulgular,
                    r.MuayeneNotu.Tani,
                    r.MuayeneNotu.Tedavi,
                    r.MuayeneNotu.Notlar
                } : null
            })
            .FirstOrDefaultAsync();

        if (randevu == null)
        {
            return Result<MuayeneNotuFormViewModel>.Basarisiz(MuayeneNotuHata.Bulunamadi);
        }

        if (randevu.Durum != RandevuDurumu.Tamamlandi)
        {
            return Result<MuayeneNotuFormViewModel>.Basarisiz(MuayeneNotuHata.SadeceTamamlananRandevu);
        }

        return Result<MuayeneNotuFormViewModel>.Basari(new MuayeneNotuFormViewModel
        {
            RandevuId = randevu.Id,
            EvcilHayvanAd = randevu.EvcilHayvanAd,
            HizmetAd = randevu.HizmetAd,
            Baslangic = randevu.Baslangic,
            Bulgular = randevu.Not?.Bulgular ?? string.Empty,
            Tani = randevu.Not?.Tani ?? string.Empty,
            Tedavi = randevu.Not?.Tedavi ?? string.Empty,
            Notlar = randevu.Not?.Notlar
        });
    }

    public async Task<Result<int>> KaydetAsync(MuayeneNotuFormViewModel form)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.IsVeteriner)
        {
            return Result<int>.Basarisiz(MuayeneNotuHata.Yetkisiz);
        }

        var vetId = await _currentUser.GetVeterinerIdAsync();
        if (!vetId.HasValue)
        {
            return Result<int>.Basarisiz(MuayeneNotuHata.Yetkisiz);
        }

        var bulgular = form.Bulgular?.Trim() ?? string.Empty;
        var tani = form.Tani?.Trim() ?? string.Empty;
        var tedavi = form.Tedavi?.Trim() ?? string.Empty;
        var notlar = string.IsNullOrWhiteSpace(form.Notlar) ? null : form.Notlar.Trim();

        if (string.IsNullOrEmpty(bulgular) || string.IsNullOrEmpty(tani) || string.IsNullOrEmpty(tedavi))
        {
            return Result<int>.Basarisiz(MuayeneNotuHata.GecersizVeri);
        }

        var randevu = await _db.Randevular
            .Include(r => r.MuayeneNotu)
            .FirstOrDefaultAsync(r => r.Id == form.RandevuId && r.VeterinerId == vetId.Value);

        if (randevu == null)
        {
            return Result<int>.Basarisiz(MuayeneNotuHata.Bulunamadi);
        }

        if (randevu.Durum != RandevuDurumu.Tamamlandi)
        {
            return Result<int>.Basarisiz(MuayeneNotuHata.SadeceTamamlananRandevu);
        }

        var now = _timeProvider.GetLocalNow().DateTime;

        if (randevu.MuayeneNotu == null)
        {
            var yeniNot = new MuayeneNotu
            {
                RandevuId = randevu.Id,
                Bulgular = bulgular,
                Tani = tani,
                Tedavi = tedavi,
                Notlar = notlar,
                Tarih = now
            };
            _db.MuayeneNotlari.Add(yeniNot);
            await _db.SaveChangesAsync();
            return Result<int>.Basari(yeniNot.Id);
        }

        randevu.MuayeneNotu.Bulgular = bulgular;
        randevu.MuayeneNotu.Tani = tani;
        randevu.MuayeneNotu.Tedavi = tedavi;
        randevu.MuayeneNotu.Notlar = notlar;
        randevu.MuayeneNotu.Tarih = now;

        await _db.SaveChangesAsync();
        return Result<int>.Basari(randevu.MuayeneNotu.Id);
    }

    public async Task<MuayeneNotuDetayViewModel?> GetDetayByRandevuAsync(int randevuId)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return null;
        }

        var query = _db.MuayeneNotlari
            .AsNoTracking()
            .Where(n => n.RandevuId == randevuId);

        if (_currentUser.IsAdmin)
        {
            // Admin can view any exam note.
        }
        else if (_currentUser.IsVeteriner)
        {
            var vetId = await _currentUser.GetVeterinerIdAsync();
            if (!vetId.HasValue) return null;
            query = query.Where(n => n.Randevu!.VeterinerId == vetId.Value);
        }
        else
        {
            query = query.Where(n => n.Randevu!.EvcilHayvan!.SahipId == _currentUser.UserId);
        }

        return await query
            .Select(n => new MuayeneNotuDetayViewModel
            {
                Id = n.Id,
                RandevuId = n.RandevuId,
                EvcilHayvanAd = n.Randevu!.EvcilHayvan!.Ad,
                SahipAdSoyad = n.Randevu.EvcilHayvan.Sahip!.AdSoyad,
                VeterinerAdSoyad = n.Randevu.Veteriner!.AdSoyad,
                HizmetAd = n.Randevu.Hizmet!.Ad,
                RandevuBaslangic = n.Randevu.Baslangic,
                Bulgular = n.Bulgular,
                Tani = n.Tani,
                Tedavi = n.Tedavi,
                Notlar = n.Notlar,
                Tarih = n.Tarih
            })
            .FirstOrDefaultAsync();
    }

    public async Task<Result> SilAsync(int randevuId)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.IsAdmin)
        {
            return Result.Basarisiz(MuayeneNotuHata.Yetkisiz);
        }

        var not = await _db.MuayeneNotlari.FirstOrDefaultAsync(n => n.RandevuId == randevuId);
        if (not == null)
        {
            return Result.Basarisiz(MuayeneNotuHata.Bulunamadi);
        }

        _db.MuayeneNotlari.Remove(not);
        await _db.SaveChangesAsync();
        return Result.Basari();
    }
}
