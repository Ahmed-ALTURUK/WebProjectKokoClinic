using Koko.Web;
using Koko.Web.Api;
using Koko.Web.Data;
using Koko.Web.Dtos;
using Koko.Web.Localization;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Koko.Tests;

public class ApiAndReportTests
{
    private sealed class FakeCurrentUser : ICurrentUser
    {
        public string? UserId { get; init; }
        public bool IsAuthenticated => UserId != null;
        public bool IsAdmin { get; init; }
        public bool IsVeteriner { get; init; }
        public bool IsUye { get; init; }
        public int? VeterinerId { get; init; }
        public Task<int?> GetVeterinerIdAsync() => Task.FromResult(VeterinerId);
    }

    private sealed class StubLocalizer : IStringLocalizer<SharedResource>
    {
        public LocalizedString this[string name] => new(name, name, false);
        public LocalizedString this[string name, params object[] arguments] => new(name, string.Format(name, arguments), false);
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => Array.Empty<LocalizedString>();
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FixedTimeProvider(DateTime localNow)
            => _now = new DateTimeOffset(localNow, TimeZoneInfo.Local.GetUtcOffset(localNow));
        public override DateTimeOffset GetUtcNow() => _now.ToUniversalTime();
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Local;
    }

    private static async Task<(SqliteConnection Conn, AppDbContext Db)> CreateDbAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();
        return (conn, db);
    }

    [Fact]
    public async Task HizmetRaporu_CountsOnlyOnaylandiAndTamamlandi_AndRespectsDateFilter()
    {
        var (conn, db) = await CreateDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var u1 = new ApplicationUser { Id = "u1", UserName = "u1@t.local", Email = "u1@t.local", AdSoyad = "Uye" };
        var v1u = new ApplicationUser { Id = "v1", UserName = "v1@t.local", Email = "v1@t.local", AdSoyad = "Vet" };
        db.Users.AddRange(u1, v1u);

        var vet = new Veteriner { AdSoyad = "Dr. A", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = v1u.Id, AktifMi = true };
        var h1 = new Hizmet { Ad = "Muayene", Aciklama = "A", SureDakika = 30, Ucret = 500m, IkonAdi = "paw", AktifMi = true };
        var h2 = new Hizmet { Ad = "Asi", Aciklama = "B", SureDakika = 15, Ucret = 300m, IkonAdi = "paw", AktifMi = true };
        var pet = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = u1.Id };
        db.AddRange(vet, h1, h2, pet);
        await db.SaveChangesAsync();

        // Included: 1 Onaylandi (500) + 1 Tamamlandi (500) for h1, 1 Tamamlandi (300) for h2
        // Excluded: 1 Bekliyor (500) + 1 Reddedildi (300)
        db.Randevular.AddRange(
            new Randevu { EvcilHayvanId = pet.Id, HizmetId = h1.Id, VeterinerId = vet.Id, Baslangic = new DateTime(2026, 12, 10, 10, 0, 0), Bitis = new DateTime(2026, 12, 10, 10, 30, 0), SureDakika = 30, Ucret = 500m, Durum = RandevuDurumu.Onaylandi },
            new Randevu { EvcilHayvanId = pet.Id, HizmetId = h1.Id, VeterinerId = vet.Id, Baslangic = new DateTime(2026, 12, 11, 10, 0, 0), Bitis = new DateTime(2026, 12, 11, 10, 30, 0), SureDakika = 30, Ucret = 500m, Durum = RandevuDurumu.Tamamlandi },
            new Randevu { EvcilHayvanId = pet.Id, HizmetId = h2.Id, VeterinerId = vet.Id, Baslangic = new DateTime(2026, 12, 12, 10, 0, 0), Bitis = new DateTime(2026, 12, 12, 10, 15, 0), SureDakika = 15, Ucret = 300m, Durum = RandevuDurumu.Tamamlandi },
            new Randevu { EvcilHayvanId = pet.Id, HizmetId = h1.Id, VeterinerId = vet.Id, Baslangic = new DateTime(2026, 12, 13, 10, 0, 0), Bitis = new DateTime(2026, 12, 13, 10, 30, 0), SureDakika = 30, Ucret = 500m, Durum = RandevuDurumu.Bekliyor },
            new Randevu { EvcilHayvanId = pet.Id, HizmetId = h2.Id, VeterinerId = vet.Id, Baslangic = new DateTime(2026, 12, 14, 10, 0, 0), Bitis = new DateTime(2026, 12, 14, 10, 15, 0), SureDakika = 15, Ucret = 300m, Durum = RandevuDurumu.Reddedildi, RedNedeni = "Iptal" }
        );
        await db.SaveChangesAsync();

        var svc = new RaporService(db);
        var full = await svc.GetHizmetRaporuAsync();

        Assert.Equal(3, full.ToplamRandevu);
        Assert.Equal(1300m, full.ToplamCiro);
        Assert.Equal(2, full.Hizmetler.Count);
        Assert.Equal(1000m, full.Hizmetler.First(x => x.HizmetId == h1.Id).Ciro);
        Assert.Equal(300m, full.Hizmetler.First(x => x.HizmetId == h2.Id).Ciro);

        // Date filter: only 2026-12-10 .. 2026-12-11 -> excludes h2 on Dec 12
        var filtered = await svc.GetHizmetRaporuAsync(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 11));
        Assert.Equal(2, filtered.ToplamRandevu);
        Assert.Equal(1000m, filtered.ToplamCiro);
        Assert.Single(filtered.Hizmetler);
    }

    [Fact]
    public async Task HayvanlarApi_Returns200ForOwnPet_And404ForAnotherUsersPet()
    {
        var (conn, db) = await CreateDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var u1 = new ApplicationUser { Id = "u1", UserName = "u1@t.local", Email = "u1@t.local", AdSoyad = "Uye 1" };
        var u2 = new ApplicationUser { Id = "u2", UserName = "u2@t.local", Email = "u2@t.local", AdSoyad = "Uye 2" };
        db.Users.AddRange(u1, u2);

        var pet1 = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = u1.Id };
        var pet2 = new EvcilHayvan { Ad = "Mavis", Tur = EvcilHayvanTuru.Kus, Irk = "Muhabbet", DogumTarihi = new DateOnly(2024, 1, 1), Kilo = 0.05m, SahipId = u2.Id };
        db.AddRange(pet1, pet2);
        await db.SaveChangesAsync();

        db.AsiKayitlari.Add(new AsiKaydi
        {
            EvcilHayvanId = pet1.Id,
            AsiAdi = "Kuduz",
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(-20)),
            SonrakiDozTarihi = DateOnly.FromDateTime(DateTime.Today.AddDays(345))
        });
        await db.SaveChangesAsync();

        var asiSvc = new AsiKaydiService(db, new FakeCurrentUser { UserId = u1.Id, IsUye = true });
        var controller = new HayvanlarApiController(asiSvc);

        // Own pet -> 200 with gecmis & yaklasan
        var ownResult = await controller.GetAsilar(pet1.Id);
        var ok = Assert.IsType<OkObjectResult>(ownResult.Result);
        var dto = Assert.IsType<HayvanAsilarApiDto>(ok.Value);
        Assert.Single(dto.Gecmis);
        Assert.Single(dto.Yaklasan);

        // Another user's pet -> 404 ProblemDetails
        var foreignResult = await controller.GetAsilar(pet2.Id);
        var obj = Assert.IsType<ObjectResult>(foreignResult.Result);
        Assert.Equal(StatusCodes.Status404NotFound, obj.StatusCode);
    }

    [Fact]
    public async Task RandevularApi_Returns201OnCreate_And409OnConflict()
    {
        var (conn, db) = await CreateDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var fixedNow = new DateTime(2026, 12, 7, 9, 0, 0);
        var tuesday = new DateOnly(2026, 12, 8);

        var u1 = new ApplicationUser { Id = "u1", UserName = "u1@t.local", Email = "u1@t.local", AdSoyad = "Uye 1" };
        var v1u = new ApplicationUser { Id = "v1", UserName = "v1@t.local", Email = "v1@t.local", AdSoyad = "Dr. Bir" };
        db.Users.AddRange(u1, v1u);

        db.KlinikCalismaSaatleri.Add(new KlinikCalismaSaati
        {
            Gun = DayOfWeek.Tuesday,
            AcilisSaati = new TimeOnly(9, 0),
            KapanisSaati = new TimeOnly(17, 0),
            KapaliMi = false
        });

        var hizmet = new Hizmet { Ad = "Muayene", Aciklama = "Genel", SureDakika = 30, Ucret = 500m, IkonAdi = "paw", AktifMi = true };
        var vet = new Veteriner { AdSoyad = "Dr. Bir", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = v1u.Id, AktifMi = true, Hizmetler = new List<Hizmet> { hizmet } };
        var pet = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = u1.Id };
        db.AddRange(hizmet, vet, pet);
        await db.SaveChangesAsync();

        db.VeterinerMusaitlikler.Add(new VeterinerMusaitlik
        {
            VeterinerId = vet.Id,
            Gun = DayOfWeek.Tuesday,
            BaslangicSaati = new TimeOnly(9, 0),
            BitisSaati = new TimeOnly(17, 0)
        });
        await db.SaveChangesAsync();

        var randevuSvc = new RandevuService(db, new FakeCurrentUser { UserId = u1.Id, IsUye = true }, new FixedTimeProvider(fixedNow));
        var controller = new RandevularApiController(randevuSvc, new StubLocalizer());

        var payload = new RandevuOlusturDto
        {
            EvcilHayvanId = pet.Id,
            HizmetId = hizmet.Id,
            VeterinerId = vet.Id,
            Baslangic = tuesday.ToDateTime(new TimeOnly(10, 0)),
            SahipNotu = "API test"
        };

        // First booking -> 201 Created
        var first = await controller.Create(payload);
        var created = Assert.IsType<CreatedAtActionResult>(first.Result);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);

        // Overlapping booking -> 409 Conflict
        var conflict = await controller.Create(payload);
        var obj = Assert.IsType<ObjectResult>(conflict.Result);
        Assert.Equal(StatusCodes.Status409Conflict, obj.StatusCode);
    }

    [Fact]
    public async Task TokenService_StoresSha256HashOnly_UpdatesLastUsed_AndRejectsRevokedOrMissingToken()
    {
        var (conn, db) = await CreateDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var u1 = new ApplicationUser { Id = "u1", UserName = "u1@t.local", Email = "u1@t.local", AdSoyad = "Uye 1" };
        db.Users.Add(u1);
        await db.SaveChangesAsync();

        var tokenSvc = new KisiselErisimAnahtariService(db, new FakeCurrentUser { UserId = u1.Id, IsUye = true });

        var created = await tokenSvc.OlusturAsync("Test Key");
        Assert.True(created.BasariliMi);
        var plain = created.Deger!.AcikAnahtar;
        Assert.StartsWith("koko_", plain);

        // Stored row holds SHA-256 hash, NOT the plain token
        var row = await db.KisiselErisimAnahtarlari.SingleAsync();
        Assert.NotEqual(plain, row.TokenHash);
        Assert.Equal(KisiselErisimAnahtariService.HashToken(plain), row.TokenHash);
        Assert.Null(row.SonKullanimTarihi);

        // Valid token authenticates and sets SonKullanimTarihi
        var verifiedUser = await tokenSvc.DogrulaVeKullanAsync(plain);
        Assert.Equal(u1.Id, verifiedUser);
        await db.Entry(row).ReloadAsync();
        Assert.NotNull(row.SonKullanimTarihi);

        // Missing or wrong token fails -> null (results in 401 in handler)
        Assert.Null(await tokenSvc.DogrulaVeKullanAsync(""));
        Assert.Null(await tokenSvc.DogrulaVeKullanAsync("koko_wrong_token"));

        // Revoked token fails -> null (results in 401 in handler)
        Assert.True((await tokenSvc.IptalEtAsync(row.Id)).BasariliMi);
        Assert.Null(await tokenSvc.DogrulaVeKullanAsync(plain));
    }
}
