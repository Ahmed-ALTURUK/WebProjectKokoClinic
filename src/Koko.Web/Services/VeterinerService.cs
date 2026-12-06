using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class VeterinerService : IVeterinerService
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IFileUploadService _fileUpload;

    public VeterinerService(
        AppDbContext db,
        UserManager<ApplicationUser> userManager,
        IFileUploadService fileUpload)
    {
        _db = db;
        _userManager = userManager;
        _fileUpload = fileUpload;
    }

    public async Task<PagedResult<VeterinerListeItemViewModel>> ListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.Veterinerler.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(v => v.AdSoyad.Contains(term) || v.Unvan.Contains(term) || v.Kullanici!.Email!.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(v => v.AktifMi)
            .ThenBy(v => v.AdSoyad)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(v => new VeterinerListeItemViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan,
                Eposta = v.Kullanici!.Email ?? string.Empty,
                FotografYolu = v.FotografYolu,
                AktifMi = v.AktifMi,
                RandevuSayisi = v.Randevular.Count,
                Uzmanliklar = v.UzmanlikAlanlari.OrderBy(u => u.Ad).Select(u => u.Ad).ToList()
            })
            .ToListAsync();

        return new PagedResult<VeterinerListeItemViewModel>
        {
            Items = items,
            Page = sayfa,
            PageSize = sayfaBoyutu,
            TotalCount = total,
            Search = arama?.Trim()
        };
    }

    public async Task<VeterinerDetayAdminViewModel?> GetDetayAsync(int id)
    {
        return await _db.Veterinerler
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new VeterinerDetayAdminViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan,
                Biyografi = v.Biyografi,
                Eposta = v.Kullanici!.Email ?? string.Empty,
                FotografYolu = v.FotografYolu,
                AktifMi = v.AktifMi,
                RandevuSayisi = v.Randevular.Count,
                Uzmanliklar = v.UzmanlikAlanlari.OrderBy(u => u.Ad).Select(u => u.Ad).ToList(),
                Hizmetler = v.Hizmetler.OrderBy(h => h.Ad).Select(h => h.Ad).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<VeterinerCreateViewModel> GetCreateFormAsync()
    {
        var form = new VeterinerCreateViewModel();
        await PopulateSeceneklerAsync(form);
        return form;
    }

    public async Task<VeterinerEditViewModel?> GetEditFormAsync(int id)
    {
        var form = await _db.Veterinerler
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new VeterinerEditViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Eposta = v.Kullanici!.Email ?? string.Empty,
                Unvan = v.Unvan,
                Biyografi = v.Biyografi,
                MevcutFotografYolu = v.FotografYolu,
                AktifMi = v.AktifMi,
                SeciliUzmanlikIdler = v.UzmanlikAlanlari.Select(u => u.Id).ToList(),
                SeciliHizmetIdler = v.Hizmetler.Select(h => h.Id).ToList()
            })
            .FirstOrDefaultAsync();

        if (form != null)
        {
            await PopulateSeceneklerAsync(form);
        }

        return form;
    }

    public async Task PopulateSeceneklerAsync(VeterinerCreateViewModel form)
    {
        form.TumUzmanliklar = await GetUzmanlikSecenekleriAsync();
        form.TumHizmetler = await GetHizmetSecenekleriAsync();
    }

    public async Task PopulateSeceneklerAsync(VeterinerEditViewModel form)
    {
        form.TumUzmanliklar = await GetUzmanlikSecenekleriAsync();
        form.TumHizmetler = await GetHizmetSecenekleriAsync();
    }

    public async Task<Result<int>> OlusturAsync(VeterinerCreateViewModel form)
    {
        var email = form.Eposta?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(form.AdSoyad) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(form.IlkSifre) || form.IlkSifre.Length < 3 ||
            string.IsNullOrWhiteSpace(form.Unvan) || string.IsNullOrWhiteSpace(form.Biyografi))
        {
            return Result<int>.Basarisiz(YonetimHata.GecersizVeri);
        }

        if (await _userManager.FindByEmailAsync(email) != null)
        {
            return Result<int>.Basarisiz(YonetimHata.EpostaKullanimda);
        }

        string? uploadedPhoto = null;
        if (form.Fotograf != null && form.Fotograf.Length > 0)
        {
            var uploadRes = await _fileUpload.UploadImageAsync(form.Fotograf, "veterinerler");
            if (!uploadRes.BasariliMi)
            {
                return Result<int>.Basarisiz(uploadRes.Hata!);
            }
            uploadedPhoto = uploadRes.Deger;
        }

        // Create ApplicationUser + role Veteriner + Veteriner row inside ONE database transaction.
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                AdSoyad = form.AdSoyad.Trim()
            };

            var createRes = await _userManager.CreateAsync(user, form.IlkSifre);
            if (!createRes.Succeeded)
            {
                await transaction.RollbackAsync();
                _fileUpload.Delete(uploadedPhoto);
                return Result<int>.Basarisiz(YonetimHata.KullaniciOlusturulamadi);
            }

            var roleRes = await _userManager.AddToRoleAsync(user, Roles.Veteriner);
            if (!roleRes.Succeeded)
            {
                await transaction.RollbackAsync();
                _fileUpload.Delete(uploadedPhoto);
                return Result<int>.Basarisiz(YonetimHata.KullaniciOlusturulamadi);
            }

            var uzmanliklar = await _db.UzmanlikAlanlari
                .Where(u => form.SeciliUzmanlikIdler.Contains(u.Id))
                .ToListAsync();

            var hizmetler = await _db.Hizmetler
                .Where(h => form.SeciliHizmetIdler.Contains(h.Id))
                .ToListAsync();

            var vet = new Veteriner
            {
                AdSoyad = form.AdSoyad.Trim(),
                Unvan = form.Unvan.Trim(),
                Biyografi = form.Biyografi.Trim(),
                FotografYolu = uploadedPhoto,
                KullaniciId = user.Id,
                AktifMi = true,
                UzmanlikAlanlari = uzmanliklar,
                Hizmetler = hizmetler
            };

            _db.Veterinerler.Add(vet);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return Result<int>.Basari(vet.Id);
        }
        catch
        {
            await transaction.RollbackAsync();
            _fileUpload.Delete(uploadedPhoto);
            throw;
        }
    }

    public async Task<Result> GuncelleAsync(int id, VeterinerEditViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.AdSoyad) ||
            string.IsNullOrWhiteSpace(form.Unvan) ||
            string.IsNullOrWhiteSpace(form.Biyografi))
        {
            return Result.Basarisiz(YonetimHata.GecersizVeri);
        }

        var vet = await _db.Veterinerler
            .Include(v => v.Kullanici)
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vet == null)
        {
            return Result.Basarisiz(YonetimHata.Bulunamadi);
        }

        if (form.Fotograf != null && form.Fotograf.Length > 0)
        {
            var uploadRes = await _fileUpload.UploadImageAsync(form.Fotograf, "veterinerler", vet.FotografYolu);
            if (!uploadRes.BasariliMi)
            {
                return Result.Basarisiz(uploadRes.Hata!);
            }
            vet.FotografYolu = uploadRes.Deger;
        }

        vet.AdSoyad = form.AdSoyad.Trim();
        vet.Unvan = form.Unvan.Trim();
        vet.Biyografi = form.Biyografi.Trim();
        vet.AktifMi = form.AktifMi;
        if (vet.Kullanici != null)
        {
            vet.Kullanici.AdSoyad = vet.AdSoyad;
        }

        vet.UzmanlikAlanlari.Clear();
        var yeniUzmanliklar = await _db.UzmanlikAlanlari
            .Where(u => form.SeciliUzmanlikIdler.Contains(u.Id))
            .ToListAsync();
        foreach (var u in yeniUzmanliklar)
        {
            vet.UzmanlikAlanlari.Add(u);
        }

        vet.Hizmetler.Clear();
        var yeniHizmetler = await _db.Hizmetler
            .Where(h => form.SeciliHizmetIdler.Contains(h.Id))
            .ToListAsync();
        foreach (var h in yeniHizmetler)
        {
            vet.Hizmetler.Add(h);
        }

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result<bool>> SilVeyaPasifYapAsync(int id)
    {
        var vet = await _db.Veterinerler.FindAsync(id);
        if (vet == null)
        {
            return Result<bool>.Basarisiz(YonetimHata.Bulunamadi);
        }

        // Rule 9: Vet with appointment or vaccine history is deactivated instead of deleted.
        var hasHistory = await _db.Randevular.AnyAsync(r => r.VeterinerId == id) ||
                         await _db.AsiKayitlari.AnyAsync(a => a.VeterinerId == id);
        if (hasHistory)
        {
            vet.AktifMi = false;
            await _db.SaveChangesAsync();
            return Result<bool>.Basari(false);
        }

        var oldPhoto = vet.FotografYolu;
        var user = await _userManager.FindByIdAsync(vet.KullaniciId);

        await using var transaction = await _db.Database.BeginTransactionAsync();
        _db.Veterinerler.Remove(vet);
        await _db.SaveChangesAsync();

        if (user != null)
        {
            await _userManager.DeleteAsync(user);
        }

        await transaction.CommitAsync();
        _fileUpload.Delete(oldPhoto);
        return Result<bool>.Basari(true);
    }

    private Task<List<SecimItemViewModel>> GetUzmanlikSecenekleriAsync() =>
        _db.UzmanlikAlanlari.AsNoTracking()
            .OrderBy(u => u.Ad)
            .Select(u => new SecimItemViewModel { Id = u.Id, Ad = u.Ad })
            .ToListAsync();

    private Task<List<SecimItemViewModel>> GetHizmetSecenekleriAsync() =>
        _db.Hizmetler.AsNoTracking()
            .Where(h => h.AktifMi)
            .OrderBy(h => h.Ad)
            .Select(h => new SecimItemViewModel { Id = h.Id, Ad = h.Ad })
            .ToListAsync();
}
