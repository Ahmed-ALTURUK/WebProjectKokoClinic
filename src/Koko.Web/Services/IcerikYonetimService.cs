using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class IcerikYonetimService : IIcerikYonetimService
{
    private readonly AppDbContext _db;
    private readonly IFileUploadService _fileUpload;

    public IcerikYonetimService(AppDbContext db, IFileUploadService fileUpload)
    {
        _db = db;
        _fileUpload = fileUpload;
    }

    // --- BLOG ---
    public async Task<PagedResult<BlogFormViewModel>> BlogListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.BlogYazilari.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(b => b.Baslik.Contains(term) || b.Ozet.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(b => b.YayinTarihi)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(b => new BlogFormViewModel
            {
                Id = b.Id,
                Baslik = b.Baslik,
                Ozet = b.Ozet,
                Icerik = b.Icerik,
                MevcutGorselYolu = b.GorselYolu,
                YayinTarihi = b.YayinTarihi
            })
            .ToListAsync();

        return new PagedResult<BlogFormViewModel> { Items = items, Page = sayfa, PageSize = sayfaBoyutu, TotalCount = total, Search = arama?.Trim() };
    }

    public Task<BlogFormViewModel?> BlogGetirAsync(int id) =>
        _db.BlogYazilari.AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BlogFormViewModel
            {
                Id = b.Id,
                Baslik = b.Baslik,
                Ozet = b.Ozet,
                Icerik = b.Icerik,
                MevcutGorselYolu = b.GorselYolu,
                YayinTarihi = b.YayinTarihi
            })
            .FirstOrDefaultAsync();

    public async Task<Result<int>> BlogOlusturAsync(BlogFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Baslik) || string.IsNullOrWhiteSpace(form.Ozet) || string.IsNullOrWhiteSpace(form.Icerik))
            return Result<int>.Basarisiz(YonetimHata.GecersizVeri);

        string? imagePath = null;
        if (form.Gorsel != null && form.Gorsel.Length > 0)
        {
            var upload = await _fileUpload.UploadImageAsync(form.Gorsel, "blog");
            if (!upload.BasariliMi) return Result<int>.Basarisiz(upload.Hata!);
            imagePath = upload.Deger;
        }

        var entity = new BlogYazisi
        {
            Baslik = form.Baslik.Trim(),
            Ozet = form.Ozet.Trim(),
            Icerik = form.Icerik.Trim(),
            GorselYolu = imagePath,
            YayinTarihi = form.YayinTarihi == default ? DateTime.Now : form.YayinTarihi
        };

        _db.BlogYazilari.Add(entity);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(entity.Id);
    }

    public async Task<Result> BlogGuncelleAsync(int id, BlogFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Baslik) || string.IsNullOrWhiteSpace(form.Ozet) || string.IsNullOrWhiteSpace(form.Icerik))
            return Result.Basarisiz(YonetimHata.GecersizVeri);

        var entity = await _db.BlogYazilari.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);

        if (form.Gorsel != null && form.Gorsel.Length > 0)
        {
            var upload = await _fileUpload.UploadImageAsync(form.Gorsel, "blog", entity.GorselYolu);
            if (!upload.BasariliMi) return Result.Basarisiz(upload.Hata!);
            entity.GorselYolu = upload.Deger;
        }

        entity.Baslik = form.Baslik.Trim();
        entity.Ozet = form.Ozet.Trim();
        entity.Icerik = form.Icerik.Trim();
        entity.YayinTarihi = form.YayinTarihi == default ? entity.YayinTarihi : form.YayinTarihi;

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> BlogSilAsync(int id)
    {
        var entity = await _db.BlogYazilari.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);

        var oldPath = entity.GorselYolu;
        _db.BlogYazilari.Remove(entity);
        await _db.SaveChangesAsync();
        _fileUpload.Delete(oldPath);
        return Result.Basari();
    }

    // --- SSS ---
    public async Task<PagedResult<SssFormViewModel>> SssListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.Sssler.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(s => s.Soru.Contains(term) || s.Cevap.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(s => s.Sira)
            .ThenBy(s => s.Id)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(s => new SssFormViewModel { Id = s.Id, Soru = s.Soru, Cevap = s.Cevap, Sira = s.Sira })
            .ToListAsync();

        return new PagedResult<SssFormViewModel> { Items = items, Page = sayfa, PageSize = sayfaBoyutu, TotalCount = total, Search = arama?.Trim() };
    }

    public Task<SssFormViewModel?> SssGetirAsync(int id) =>
        _db.Sssler.AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SssFormViewModel { Id = s.Id, Soru = s.Soru, Cevap = s.Cevap, Sira = s.Sira })
            .FirstOrDefaultAsync();

    public async Task<Result<int>> SssOlusturAsync(SssFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Soru) || string.IsNullOrWhiteSpace(form.Cevap))
            return Result<int>.Basarisiz(YonetimHata.GecersizVeri);

        var entity = new Sss { Soru = form.Soru.Trim(), Cevap = form.Cevap.Trim(), Sira = form.Sira };
        _db.Sssler.Add(entity);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(entity.Id);
    }

    public async Task<Result> SssGuncelleAsync(int id, SssFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Soru) || string.IsNullOrWhiteSpace(form.Cevap))
            return Result.Basarisiz(YonetimHata.GecersizVeri);

        var entity = await _db.Sssler.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);

        entity.Soru = form.Soru.Trim();
        entity.Cevap = form.Cevap.Trim();
        entity.Sira = form.Sira;
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> SssSilAsync(int id)
    {
        var entity = await _db.Sssler.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);
        _db.Sssler.Remove(entity);
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    // --- MUSTERI YORUMLARI ---
    public async Task<PagedResult<MusteriYorumuFormViewModel>> YorumListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.MusteriYorumlari.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(y => y.AdSoyad.Contains(term) || y.Yorum.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(y => y.Id)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(y => new MusteriYorumuFormViewModel { Id = y.Id, AdSoyad = y.AdSoyad, Yorum = y.Yorum, Puan = y.Puan, YayindaMi = y.YayindaMi })
            .ToListAsync();

        return new PagedResult<MusteriYorumuFormViewModel> { Items = items, Page = sayfa, PageSize = sayfaBoyutu, TotalCount = total, Search = arama?.Trim() };
    }

    public Task<MusteriYorumuFormViewModel?> YorumGetirAsync(int id) =>
        _db.MusteriYorumlari.AsNoTracking()
            .Where(y => y.Id == id)
            .Select(y => new MusteriYorumuFormViewModel { Id = y.Id, AdSoyad = y.AdSoyad, Yorum = y.Yorum, Puan = y.Puan, YayindaMi = y.YayindaMi })
            .FirstOrDefaultAsync();

    public async Task<Result<int>> YorumOlusturAsync(MusteriYorumuFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.AdSoyad) || string.IsNullOrWhiteSpace(form.Yorum) || form.Puan is < 1 or > 5)
            return Result<int>.Basarisiz(YonetimHata.GecersizVeri);

        var entity = new MusteriYorumu
        {
            AdSoyad = form.AdSoyad.Trim(),
            Yorum = form.Yorum.Trim(),
            Puan = form.Puan,
            YayindaMi = form.YayindaMi
        };
        _db.MusteriYorumlari.Add(entity);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(entity.Id);
    }

    public async Task<Result> YorumGuncelleAsync(int id, MusteriYorumuFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.AdSoyad) || string.IsNullOrWhiteSpace(form.Yorum) || form.Puan is < 1 or > 5)
            return Result.Basarisiz(YonetimHata.GecersizVeri);

        var entity = await _db.MusteriYorumlari.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);

        entity.AdSoyad = form.AdSoyad.Trim();
        entity.Yorum = form.Yorum.Trim();
        entity.Puan = form.Puan;
        entity.YayindaMi = form.YayindaMi;
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> YorumSilAsync(int id)
    {
        var entity = await _db.MusteriYorumlari.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);
        _db.MusteriYorumlari.Remove(entity);
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    // --- GALERI ---
    public async Task<PagedResult<GaleriFotoFormViewModel>> GaleriListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 12)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.GaleriFotolar.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(g => g.Baslik.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(g => g.Sira)
            .ThenBy(g => g.Id)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(g => new GaleriFotoFormViewModel { Id = g.Id, Baslik = g.Baslik, MevcutGorselYolu = g.GorselYolu, Sira = g.Sira })
            .ToListAsync();

        return new PagedResult<GaleriFotoFormViewModel> { Items = items, Page = sayfa, PageSize = sayfaBoyutu, TotalCount = total, Search = arama?.Trim() };
    }

    public Task<GaleriFotoFormViewModel?> GaleriGetirAsync(int id) =>
        _db.GaleriFotolar.AsNoTracking()
            .Where(g => g.Id == id)
            .Select(g => new GaleriFotoFormViewModel { Id = g.Id, Baslik = g.Baslik, MevcutGorselYolu = g.GorselYolu, Sira = g.Sira })
            .FirstOrDefaultAsync();

    public async Task<Result<int>> GaleriOlusturAsync(GaleriFotoFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Baslik))
            return Result<int>.Basarisiz(YonetimHata.GecersizVeri);

        var upload = await _fileUpload.UploadImageAsync(form.Gorsel, "galeri");
        if (!upload.BasariliMi) return Result<int>.Basarisiz(upload.Hata!);

        var entity = new GaleriFoto
        {
            Baslik = form.Baslik.Trim(),
            GorselYolu = upload.Deger!,
            Sira = form.Sira
        };

        _db.GaleriFotolar.Add(entity);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(entity.Id);
    }

    public async Task<Result> GaleriGuncelleAsync(int id, GaleriFotoFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Baslik))
            return Result.Basarisiz(YonetimHata.GecersizVeri);

        var entity = await _db.GaleriFotolar.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);

        if (form.Gorsel != null && form.Gorsel.Length > 0)
        {
            var upload = await _fileUpload.UploadImageAsync(form.Gorsel, "galeri", entity.GorselYolu);
            if (!upload.BasariliMi) return Result.Basarisiz(upload.Hata!);
            entity.GorselYolu = upload.Deger!;
        }

        entity.Baslik = form.Baslik.Trim();
        entity.Sira = form.Sira;
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> GaleriSilAsync(int id)
    {
        var entity = await _db.GaleriFotolar.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);

        var oldPath = entity.GorselYolu;
        _db.GaleriFotolar.Remove(entity);
        await _db.SaveChangesAsync();
        _fileUpload.Delete(oldPath);
        return Result.Basari();
    }

    // --- ILETISIM MESAJLARI ---
    public async Task<PagedResult<IletisimMesajiListeItemViewModel>> MesajListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 15)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.IletisimMesajlari.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(m => m.AdSoyad.Contains(term) || m.Eposta.Contains(term) || m.Konu.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(m => m.OkunduMu)
            .ThenByDescending(m => m.Tarih)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(m => new IletisimMesajiListeItemViewModel
            {
                Id = m.Id,
                AdSoyad = m.AdSoyad,
                Eposta = m.Eposta,
                Konu = m.Konu,
                Tarih = m.Tarih,
                OkunduMu = m.OkunduMu
            })
            .ToListAsync();

        return new PagedResult<IletisimMesajiListeItemViewModel> { Items = items, Page = sayfa, PageSize = sayfaBoyutu, TotalCount = total, Search = arama?.Trim() };
    }

    public async Task<IletisimMesajiDetayViewModel?> MesajGetirVeOkunduIsaretleAsync(int id)
    {
        var entity = await _db.IletisimMesajlari.FindAsync(id);
        if (entity == null) return null;

        if (!entity.OkunduMu)
        {
            entity.OkunduMu = true;
            await _db.SaveChangesAsync();
        }

        return new IletisimMesajiDetayViewModel
        {
            Id = entity.Id,
            AdSoyad = entity.AdSoyad,
            Eposta = entity.Eposta,
            Konu = entity.Konu,
            Mesaj = entity.Mesaj,
            Tarih = entity.Tarih,
            OkunduMu = entity.OkunduMu
        };
    }

    public Task<IletisimMesajiDetayViewModel?> MesajGetirAsync(int id) =>
        _db.IletisimMesajlari.AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new IletisimMesajiDetayViewModel
            {
                Id = m.Id,
                AdSoyad = m.AdSoyad,
                Eposta = m.Eposta,
                Konu = m.Konu,
                Mesaj = m.Mesaj,
                Tarih = m.Tarih,
                OkunduMu = m.OkunduMu
            })
            .FirstOrDefaultAsync();

    public async Task<Result> MesajSilAsync(int id)
    {
        var entity = await _db.IletisimMesajlari.FindAsync(id);
        if (entity == null) return Result.Basarisiz(YonetimHata.Bulunamadi);

        _db.IletisimMesajlari.Remove(entity);
        await _db.SaveChangesAsync();
        return Result.Basari();
    }
}
