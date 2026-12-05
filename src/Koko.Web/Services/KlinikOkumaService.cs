using Koko.Web.Data;
using Koko.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class KlinikOkumaService : IKlinikOkumaService
{
    private readonly AppDbContext _db;

    public KlinikOkumaService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<LayoutBilgiViewModel> GetLayoutBilgiAsync()
    {
        var bilgi = await _db.KlinikBilgiler
            .AsNoTracking()
            .Select(k => new LayoutBilgiViewModel
            {
                Ad = k.Ad,
                Adres = k.Adres,
                Telefon = k.Telefon,
                AcilTelefon = k.AcilTelefon,
                Eposta = k.Eposta
            })
            .FirstOrDefaultAsync() ?? new LayoutBilgiViewModel();

        bilgi.Hizmetler = await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.AktifMi)
            .OrderBy(h => h.Id)
            .Take(5)
            .Select(h => new HizmetKisaViewModel
            {
                Id = h.Id,
                Ad = h.Ad
            })
            .ToListAsync();

        return bilgi;
    }

    public async Task<HomeViewModel> GetHomeAsync()
    {
        var hizmetler = await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.AktifMi)
            .OrderBy(h => h.Id)
            .Select(h => new HizmetKartViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                Aciklama = h.Aciklama,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                IkonAdi = h.IkonAdi
            })
            .ToListAsync();

        var veterinerler = await GetVeterinerlerAsync();

        var yorumlar = await _db.MusteriYorumlari
            .AsNoTracking()
            .Where(y => y.YayindaMi)
            .OrderByDescending(y => y.Id)
            .Select(y => new MusteriYorumKartViewModel
            {
                AdSoyad = y.AdSoyad,
                Yorum = y.Yorum,
                Puan = y.Puan
            })
            .ToListAsync();

        var sonBloglar = await _db.BlogYazilari
            .AsNoTracking()
            .OrderByDescending(b => b.YayinTarihi)
            .Take(3)
            .Select(b => new BlogKartViewModel
            {
                Id = b.Id,
                Baslik = b.Baslik,
                Ozet = b.Ozet,
                GorselYolu = b.GorselYolu,
                YayinTarihi = b.YayinTarihi
            })
            .ToListAsync();

        return new HomeViewModel
        {
            Hizmetler = hizmetler,
            Veterinerler = veterinerler,
            Yorumlar = yorumlar,
            SonBlogYazilari = sonBloglar,
            VarsayilanTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(1))
        };
    }

    public async Task<HakkimizdaViewModel> GetHakkimizdaAsync()
    {
        var model = await _db.KlinikBilgiler
            .AsNoTracking()
            .Select(k => new HakkimizdaViewModel
            {
                Ad = k.Ad,
                Adres = k.Adres,
                Telefon = k.Telefon,
                AcilTelefon = k.AcilTelefon,
                Eposta = k.Eposta,
                HakkimizdaMetni = k.HakkimizdaMetni
            })
            .FirstOrDefaultAsync() ?? new HakkimizdaViewModel();

        var saatler = await _db.KlinikCalismaSaatleri
            .AsNoTracking()
            .Select(s => new CalismaSaatiSatirViewModel
            {
                Gun = s.Gun,
                AcilisSaati = s.AcilisSaati,
                KapanisSaati = s.KapanisSaati,
                KapaliMi = s.KapaliMi
            })
            .ToListAsync();

        // Order Monday (1) .. Saturday (6), Sunday (0) last
        model.CalismaSaatleri = saatler
            .OrderBy(s => ((int)s.Gun + 6) % 7)
            .ToList();

        return model;
    }

    public async Task<HizmetListeViewModel> GetHizmetlerAsync(string? arama = null)
    {
        var query = _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.AktifMi);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var trimmed = arama.Trim();
            query = query.Where(h => h.Ad.Contains(trimmed) || h.Aciklama.Contains(trimmed));
        }

        var items = await query
            .OrderBy(h => h.Id)
            .Select(h => new HizmetKartViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                Aciklama = h.Aciklama,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                IkonAdi = h.IkonAdi
            })
            .ToListAsync();

        return new HizmetListeViewModel
        {
            Arama = arama?.Trim(),
            Hizmetler = items
        };
    }

    public async Task<HizmetDetayViewModel?> GetHizmetDetayAsync(int id)
    {
        return await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.Id == id && h.AktifMi)
            .Select(h => new HizmetDetayViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                Aciklama = h.Aciklama,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                IkonAdi = h.IkonAdi,
                SunanHekimler = h.Veterinerler
                    .Where(v => v.AktifMi)
                    .OrderBy(v => v.Id)
                    .Select(v => new VeterinerKartViewModel
                    {
                        Id = v.Id,
                        AdSoyad = v.AdSoyad,
                        Unvan = v.Unvan,
                        FotografYolu = v.FotografYolu,
                        Uzmanliklar = v.UzmanlikAlanlari.OrderBy(u => u.Ad).Select(u => u.Ad).ToList()
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<VeterinerKartViewModel>> GetVeterinerlerAsync()
    {
        return await _db.Veterinerler
            .AsNoTracking()
            .Where(v => v.AktifMi)
            .OrderBy(v => v.Id)
            .Select(v => new VeterinerKartViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan,
                FotografYolu = v.FotografYolu,
                Uzmanliklar = v.UzmanlikAlanlari.OrderBy(u => u.Ad).Select(u => u.Ad).ToList()
            })
            .ToListAsync();
    }

    public async Task<VeterinerDetayViewModel?> GetVeterinerDetayAsync(int id)
    {
        var model = await _db.Veterinerler
            .AsNoTracking()
            .Where(v => v.Id == id && v.AktifMi)
            .Select(v => new VeterinerDetayViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan,
                Biyografi = v.Biyografi,
                FotografYolu = v.FotografYolu,
                Uzmanliklar = v.UzmanlikAlanlari.OrderBy(u => u.Ad).Select(u => u.Ad).ToList(),
                Hizmetler = v.Hizmetler
                    .Where(h => h.AktifMi)
                    .OrderBy(h => h.Id)
                    .Select(h => new HizmetKartViewModel
                    {
                        Id = h.Id,
                        Ad = h.Ad,
                        Aciklama = h.Aciklama,
                        SureDakika = h.SureDakika,
                        Ucret = h.Ucret,
                        IkonAdi = h.IkonAdi
                    })
                    .ToList(),
                Musaitlikler = v.Musaitlikler
                    .Select(m => new VeterinerMusaitlikSatirViewModel
                    {
                        Gun = m.Gun,
                        BaslangicSaati = m.BaslangicSaati,
                        BitisSaati = m.BitisSaati
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (model != null)
        {
            model.Musaitlikler = model.Musaitlikler
                .OrderBy(m => ((int)m.Gun + 6) % 7)
                .ThenBy(m => m.BaslangicSaati)
                .ToList();
        }

        return model;
    }

    public async Task<List<GaleriFotoViewModel>> GetGaleriAsync()
    {
        return await _db.GaleriFotolar
            .AsNoTracking()
            .OrderBy(g => g.Sira)
            .ThenBy(g => g.Id)
            .Select(g => new GaleriFotoViewModel
            {
                Id = g.Id,
                Baslik = g.Baslik,
                GorselYolu = g.GorselYolu
            })
            .ToListAsync();
    }

    public async Task<List<BlogKartViewModel>> GetBlogYazilariAsync()
    {
        return await _db.BlogYazilari
            .AsNoTracking()
            .OrderByDescending(b => b.YayinTarihi)
            .Select(b => new BlogKartViewModel
            {
                Id = b.Id,
                Baslik = b.Baslik,
                Ozet = b.Ozet,
                GorselYolu = b.GorselYolu,
                YayinTarihi = b.YayinTarihi
            })
            .ToListAsync();
    }

    public async Task<BlogDetayViewModel?> GetBlogDetayAsync(int id)
    {
        return await _db.BlogYazilari
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BlogDetayViewModel
            {
                Id = b.Id,
                Baslik = b.Baslik,
                Ozet = b.Ozet,
                Icerik = b.Icerik,
                GorselYolu = b.GorselYolu,
                YayinTarihi = b.YayinTarihi
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<SssSatirViewModel>> GetSssAsync()
    {
        return await _db.Sssler
            .AsNoTracking()
            .OrderBy(s => s.Sira)
            .ThenBy(s => s.Id)
            .Select(s => new SssSatirViewModel
            {
                Id = s.Id,
                Soru = s.Soru,
                Cevap = s.Cevap,
                Sira = s.Sira
            })
            .ToListAsync();
    }
}
