using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

// Every query filters by SahipId == _currentUser.UserId so a member can never read or modify another member's pet.
public class EvcilHayvanService : IEvcilHayvanService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IFileUploadService _fileUpload;

    public EvcilHayvanService(AppDbContext db, ICurrentUser currentUser, IFileUploadService fileUpload)
    {
        _db = db;
        _currentUser = currentUser;
        _fileUpload = fileUpload;
    }

    public async Task<List<EvcilHayvanKartViewModel>> ListeleBenimAsync()
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return new List<EvcilHayvanKartViewModel>();
        }

        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _db.EvcilHayvanlar
            .AsNoTracking()
            .Where(p => p.SahipId == userId)
            .OrderBy(p => p.Ad)
            .Select(p => new EvcilHayvanKartViewModel
            {
                Id = p.Id,
                Ad = p.Ad,
                Tur = p.Tur,
                Irk = p.Irk,
                DogumTarihi = p.DogumTarihi,
                Kilo = p.Kilo,
                FotografYolu = p.FotografYolu,
                RandevuSayisi = p.Randevular.Count,
                YaklasanAsiSayisi = p.AsiKayitlari.Count(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi >= today)
            })
            .ToListAsync();
    }

    public async Task<EvcilHayvanDetayViewModel?> GetDetayAsync(int id)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrEmpty(userId)) return null;

        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _db.EvcilHayvanlar
            .AsNoTracking()
            .Where(p => p.Id == id && p.SahipId == userId)
            .Select(p => new EvcilHayvanDetayViewModel
            {
                Id = p.Id,
                Ad = p.Ad,
                Tur = p.Tur,
                Irk = p.Irk,
                DogumTarihi = p.DogumTarihi,
                Kilo = p.Kilo,
                FotografYolu = p.FotografYolu,
                Asilar = p.AsiKayitlari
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
                    .ToList(),
                Randevular = p.Randevular
                    .OrderByDescending(r => r.Baslangic)
                    .Select(r => new HayvanRandevuSatirViewModel
                    {
                        Id = r.Id,
                        Baslangic = r.Baslangic,
                        Bitis = r.Bitis,
                        HizmetAd = r.Hizmet!.Ad,
                        VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                        Durum = r.Durum,
                        Ucret = r.Ucret,
                        RedNedeni = r.RedNedeni,
                        MuayeneNotu = r.MuayeneNotu == null ? null : new MuayeneNotuOzetViewModel
                        {
                            Bulgular = r.MuayeneNotu.Bulgular,
                            Tani = r.MuayeneNotu.Tani,
                            Tedavi = r.MuayeneNotu.Tedavi,
                            Notlar = r.MuayeneNotu.Notlar,
                            Tarih = r.MuayeneNotu.Tarih
                        }
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<EvcilHayvanKartViewModel?> GetKartAsync(int id)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrEmpty(userId)) return null;

        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _db.EvcilHayvanlar
            .AsNoTracking()
            .Where(p => p.Id == id && p.SahipId == userId)
            .Select(p => new EvcilHayvanKartViewModel
            {
                Id = p.Id,
                Ad = p.Ad,
                Tur = p.Tur,
                Irk = p.Irk,
                DogumTarihi = p.DogumTarihi,
                Kilo = p.Kilo,
                FotografYolu = p.FotografYolu,
                RandevuSayisi = p.Randevular.Count,
                YaklasanAsiSayisi = p.AsiKayitlari.Count(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi >= today)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<EvcilHayvanFormViewModel?> GetFormAsync(int id)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrEmpty(userId)) return null;

        return await _db.EvcilHayvanlar
            .AsNoTracking()
            .Where(p => p.Id == id && p.SahipId == userId)
            .Select(p => new EvcilHayvanFormViewModel
            {
                Id = p.Id,
                Ad = p.Ad,
                Tur = p.Tur,
                Irk = p.Irk,
                DogumTarihi = p.DogumTarihi,
                Kilo = p.Kilo,
                MevcutFotografYolu = p.FotografYolu
            })
            .FirstOrDefaultAsync();
    }

    public async Task<Result<int>> OlusturAsync(EvcilHayvanFormViewModel form)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return Result<int>.Basarisiz(EvcilHayvanHata.Bulunamadi);
        }

        var error = ValidateForm(form);
        if (error != null)
        {
            return Result<int>.Basarisiz(error.Value);
        }

        string? photoPath = null;
        if (form.Fotograf != null && form.Fotograf.Length > 0)
        {
            var upload = await _fileUpload.UploadImageAsync(form.Fotograf, "hayvanlar");
            if (!upload.BasariliMi)
            {
                return Result<int>.Basarisiz(upload.Hata!);
            }
            photoPath = upload.Deger;
        }

        var pet = new EvcilHayvan
        {
            Ad = form.Ad.Trim(),
            Tur = form.Tur,
            Irk = form.Irk.Trim(),
            DogumTarihi = form.DogumTarihi,
            Kilo = form.Kilo,
            FotografYolu = photoPath,
            SahipId = userId
        };

        _db.EvcilHayvanlar.Add(pet);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(pet.Id);
    }

    public async Task<Result> GuncelleAsync(int id, EvcilHayvanFormViewModel form)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return Result.Basarisiz(EvcilHayvanHata.Bulunamadi);
        }

        var error = ValidateForm(form);
        if (error != null)
        {
            return Result.Basarisiz(error.Value);
        }

        // Ownership enforced in query: another member's pet returns Bulunamadi (404).
        var pet = await _db.EvcilHayvanlar.FirstOrDefaultAsync(p => p.Id == id && p.SahipId == userId);
        if (pet == null)
        {
            return Result.Basarisiz(EvcilHayvanHata.Bulunamadi);
        }

        if (form.Fotograf != null && form.Fotograf.Length > 0)
        {
            var upload = await _fileUpload.UploadImageAsync(form.Fotograf, "hayvanlar", pet.FotografYolu);
            if (!upload.BasariliMi)
            {
                return Result.Basarisiz(upload.Hata!);
            }
            pet.FotografYolu = upload.Deger;
        }

        pet.Ad = form.Ad.Trim();
        pet.Tur = form.Tur;
        pet.Irk = form.Irk.Trim();
        pet.DogumTarihi = form.DogumTarihi;
        pet.Kilo = form.Kilo;

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> SilAsync(int id)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return Result.Basarisiz(EvcilHayvanHata.Bulunamadi);
        }

        var pet = await _db.EvcilHayvanlar.FirstOrDefaultAsync(p => p.Id == id && p.SahipId == userId);
        if (pet == null)
        {
            return Result.Basarisiz(EvcilHayvanHata.Bulunamadi);
        }

        if (await _db.Randevular.AnyAsync(r => r.EvcilHayvanId == id))
        {
            return Result.Basarisiz(EvcilHayvanHata.RandevusuVarSilinemez);
        }

        var oldPhoto = pet.FotografYolu;
        _db.EvcilHayvanlar.Remove(pet);
        await _db.SaveChangesAsync();
        _fileUpload.Delete(oldPhoto);

        return Result.Basari();
    }

    private static EvcilHayvanHata? ValidateForm(EvcilHayvanFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Ad) || form.Ad.Trim().Length > 100 ||
            string.IsNullOrWhiteSpace(form.Irk) || form.Irk.Trim().Length > 100 ||
            form.Kilo < 0.01m || form.Kilo > 200m ||
            !Enum.IsDefined(form.Tur))
        {
            return EvcilHayvanHata.GecersizVeri;
        }

        if (form.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
        {
            return EvcilHayvanHata.GelecekDogumTarihi;
        }

        return null;
    }
}
