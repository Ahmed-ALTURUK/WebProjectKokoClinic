using Koko.Web.Data;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Koko.Tests;

public class RandevuWorkflowTests
{
    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FixedTimeProvider(DateTime localNow)
            => _now = new DateTimeOffset(localNow, TimeZoneInfo.Local.GetUtcOffset(localNow));

        public override DateTimeOffset GetUtcNow() => _now.ToUniversalTime();
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Local;
    }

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

    private static readonly DateTime FixedNow = new(2026, 12, 8, 12, 0, 0);

    private sealed record Fixture(
        SqliteConnection Conn,
        AppDbContext Db,
        int Vet1Id,
        int Vet2Id,
        int Pet1Id,
        int Pet2Id,
        int HizmetId) : IAsyncDisposable
    {
        public async ValueTask DisposeAsync()
        {
            await Db.DisposeAsync();
            await Conn.DisposeAsync();
        }
    }

    private static async Task<Fixture> CreateFixtureAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var u1 = new ApplicationUser { Id = "u1", UserName = "u1@t.local", Email = "u1@t.local", AdSoyad = "Uye 1" };
        var v1u = new ApplicationUser { Id = "v1", UserName = "v1@t.local", Email = "v1@t.local", AdSoyad = "Dr. Bir" };
        var v2u = new ApplicationUser { Id = "v2", UserName = "v2@t.local", Email = "v2@t.local", AdSoyad = "Dr. Iki" };
        var adm = new ApplicationUser { Id = "a1", UserName = "a@t.local", Email = "a@t.local", AdSoyad = "Admin" };
        db.Users.AddRange(u1, v1u, v2u, adm);

        var vet1 = new Veteriner { AdSoyad = "Dr. Bir", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = v1u.Id, AktifMi = true };
        var vet2 = new Veteriner { AdSoyad = "Dr. Iki", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = v2u.Id, AktifMi = true };
        var hizmet = new Hizmet { Ad = "Muayene", Aciklama = "Genel", SureDakika = 30, Ucret = 500m, IkonAdi = "paw", AktifMi = true };
        var pet1 = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = u1.Id };
        var pet2 = new EvcilHayvan { Ad = "Karabas", Tur = EvcilHayvanTuru.Kopek, Irk = "Golden", DogumTarihi = new DateOnly(2022, 1, 1), Kilo = 20m, SahipId = u1.Id };
        db.AddRange(vet1, vet2, hizmet, pet1, pet2);
        await db.SaveChangesAsync();

        return new Fixture(conn, db, vet1.Id, vet2.Id, pet1.Id, pet2.Id, hizmet.Id);
    }

    [Fact]
    public async Task Vet_CannotApproveRejectOrComplete_AnotherVetsAppointment()
    {
        await using var f = await CreateFixtureAsync();

        var r = new Randevu
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.HizmetId,
            VeterinerId = f.Vet1Id,
            Baslangic = FixedNow.AddHours(-1),
            Bitis = FixedNow.AddMinutes(-30),
            SureDakika = 30,
            Ucret = 500m,
            Durum = RandevuDurumu.Bekliyor
        };
        f.Db.Randevular.Add(r);
        await f.Db.SaveChangesAsync();

        var vet2Svc = new RandevuService(
            f.Db,
            new FakeCurrentUser { UserId = "v2", IsVeteriner = true, VeterinerId = f.Vet2Id },
            new FixedTimeProvider(FixedNow));

        Assert.Equal(RandevuHata.Bulunamadi, (await vet2Svc.OnaylaAsync(r.Id)).Hata);
        Assert.Equal(RandevuHata.Bulunamadi, (await vet2Svc.ReddetAsync(r.Id, "Uygun degil")).Hata);
        Assert.Equal(RandevuHata.Bulunamadi, (await vet2Svc.TamamlaAsync(r.Id)).Hata);

        // Vet1 (owner vet) CAN approve and then complete (since Baslangic is already in the past)
        var vet1Svc = new RandevuService(
            f.Db,
            new FakeCurrentUser { UserId = "v1", IsVeteriner = true, VeterinerId = f.Vet1Id },
            new FixedTimeProvider(FixedNow));

        Assert.True((await vet1Svc.OnaylaAsync(r.Id)).BasariliMi);
        Assert.True((await vet1Svc.TamamlaAsync(r.Id)).BasariliMi);

        var updated = await f.Db.Randevular.FindAsync(r.Id);
        Assert.Equal(RandevuDurumu.Tamamlandi, updated!.Durum);
    }

    [Fact]
    public async Task Tamamla_BeforeStartOrWhileBekliyor_FailsWithSpecificError()
    {
        await using var f = await CreateFixtureAsync();

        var futureApproved = new Randevu
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.HizmetId,
            VeterinerId = f.Vet1Id,
            Baslangic = FixedNow.AddHours(2),
            Bitis = FixedNow.AddHours(2).AddMinutes(30),
            SureDakika = 30,
            Ucret = 500m,
            Durum = RandevuDurumu.Onaylandi
        };
        var pastPending = new Randevu
        {
            EvcilHayvanId = f.Pet2Id,
            HizmetId = f.HizmetId,
            VeterinerId = f.Vet1Id,
            Baslangic = FixedNow.AddHours(-2),
            Bitis = FixedNow.AddHours(-1).AddMinutes(-30),
            SureDakika = 30,
            Ucret = 500m,
            Durum = RandevuDurumu.Bekliyor
        };
        f.Db.Randevular.AddRange(futureApproved, pastPending);
        await f.Db.SaveChangesAsync();

        var vet1Svc = new RandevuService(
            f.Db,
            new FakeCurrentUser { UserId = "v1", IsVeteriner = true, VeterinerId = f.Vet1Id },
            new FixedTimeProvider(FixedNow));

        var beforeStart = await vet1Svc.TamamlaAsync(futureApproved.Id);
        Assert.False(beforeStart.BasariliMi);
        Assert.Equal(RandevuHata.BaslamadanTamamlanamaz, beforeStart.Hata);

        var whilePending = await vet1Svc.TamamlaAsync(pastPending.Id);
        Assert.False(whilePending.BasariliMi);
        Assert.Equal(RandevuHata.GecersizDurumGecisi, whilePending.Hata);
    }

    [Fact]
    public async Task Onayla_ReChecksConflicts_AndCatchesOverlappingAppointment()
    {
        await using var f = await CreateFixtureAsync();

        // Existing Onaylandi appointment for Vet1 14:00-14:30
        var existing = new Randevu
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.HizmetId,
            VeterinerId = f.Vet1Id,
            Baslangic = FixedNow.AddHours(2),
            Bitis = FixedNow.AddHours(2).AddMinutes(30),
            SureDakika = 30,
            Ucret = 500m,
            Durum = RandevuDurumu.Onaylandi
        };
        // Overlapping Bekliyor appointment for Vet1 14:15-14:45
        var pendingConflict = new Randevu
        {
            EvcilHayvanId = f.Pet2Id,
            HizmetId = f.HizmetId,
            VeterinerId = f.Vet1Id,
            Baslangic = FixedNow.AddHours(2).AddMinutes(15),
            Bitis = FixedNow.AddHours(2).AddMinutes(45),
            SureDakika = 30,
            Ucret = 500m,
            Durum = RandevuDurumu.Bekliyor
        };
        f.Db.Randevular.AddRange(existing, pendingConflict);
        await f.Db.SaveChangesAsync();

        var vet1Svc = new RandevuService(
            f.Db,
            new FakeCurrentUser { UserId = "v1", IsVeteriner = true, VeterinerId = f.Vet1Id },
            new FixedTimeProvider(FixedNow));

        var approveRes = await vet1Svc.OnaylaAsync(pendingConflict.Id);
        Assert.False(approveRes.BasariliMi);
        Assert.Equal(RandevuHata.HekimCakisma, approveRes.Hata);
    }

    [Fact]
    public async Task Reddet_RequiresReason_AndAdminCanRejectAnyVetsAppointment()
    {
        await using var f = await CreateFixtureAsync();

        var r = new Randevu
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.HizmetId,
            VeterinerId = f.Vet1Id,
            Baslangic = FixedNow.AddHours(3),
            Bitis = FixedNow.AddHours(3).AddMinutes(30),
            SureDakika = 30,
            Ucret = 500m,
            Durum = RandevuDurumu.Bekliyor
        };
        f.Db.Randevular.Add(r);
        await f.Db.SaveChangesAsync();

        var adminSvc = new RandevuService(
            f.Db,
            new FakeCurrentUser { UserId = "a1", IsAdmin = true },
            new FixedTimeProvider(FixedNow));

        var emptyReason = await adminSvc.ReddetAsync(r.Id, "   ");
        Assert.False(emptyReason.BasariliMi);
        Assert.Equal(RandevuHata.RedNedeniZorunlu, emptyReason.Hata);

        var ok = await adminSvc.ReddetAsync(r.Id, "Hekim acil ameliyatta");
        Assert.True(ok.BasariliMi);

        var saved = await f.Db.Randevular.FindAsync(r.Id);
        Assert.Equal(RandevuDurumu.Reddedildi, saved!.Durum);
        Assert.Equal("Hekim acil ameliyatta", saved.RedNedeni);
    }
}
