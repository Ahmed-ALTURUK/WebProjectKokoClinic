using Koko.Web.Data;
using Koko.Web.Dtos;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Koko.Tests;

public class RandevuServiceTests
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

    // Fixed clock: Monday 2026-12-07 09:00 local time.
    // Tomorrow (Tuesday 2026-12-08) is open; Sunday (2026-12-13) is closed.
    private static readonly DateTime FixedNow = new(2026, 12, 7, 9, 0, 0);
    private static readonly DateOnly Monday = new(2026, 12, 7);
    private static readonly DateOnly Tuesday = new(2026, 12, 8);
    private static readonly DateOnly Sunday = new(2026, 12, 13);

    private sealed record Fixture(
        SqliteConnection Conn,
        AppDbContext Db,
        string Uye1Id,
        string Uye2Id,
        int Pet1Id,
        int Pet2Id,
        int Vet1Id,
        int Vet2Id,
        int Hizmet30Id,
        int HizmetOnlyVet2Id) : IAsyncDisposable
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

        var uye1 = new ApplicationUser { Id = "u1", UserName = "u1@t.local", Email = "u1@t.local", AdSoyad = "Uye 1" };
        var uye2 = new ApplicationUser { Id = "u2", UserName = "u2@t.local", Email = "u2@t.local", AdSoyad = "Uye 2" };
        var v1User = new ApplicationUser { Id = "v1", UserName = "v1@t.local", Email = "v1@t.local", AdSoyad = "Dr. Bir" };
        var v2User = new ApplicationUser { Id = "v2", UserName = "v2@t.local", Email = "v2@t.local", AdSoyad = "Dr. Iki" };
        db.Users.AddRange(uye1, uye2, v1User, v2User);

        // Clinic hours: Mon-Sat 09:00-17:00, Sun closed
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            db.KlinikCalismaSaatleri.Add(new KlinikCalismaSaati
            {
                Gun = day,
                AcilisSaati = new TimeOnly(9, 0),
                KapanisSaati = new TimeOnly(17, 0),
                KapaliMi = day == DayOfWeek.Sunday
            });
        }

        var hizmet30 = new Hizmet { Ad = "Muayene", Aciklama = "Genel", SureDakika = 30, Ucret = 600m, IkonAdi = "paw", AktifMi = true };
        var hizmetOnlyVet2 = new Hizmet { Ad = "Cerrahi", Aciklama = "Ameliyat", SureDakika = 60, Ucret = 2500m, IkonAdi = "paw", AktifMi = true };

        var vet1 = new Veteriner
        {
            AdSoyad = "Dr. Bir",
            Unvan = "Hekim",
            Biyografi = "Bio",
            KullaniciId = v1User.Id,
            AktifMi = true,
            Hizmetler = new List<Hizmet> { hizmet30 }
        };
        var vet2 = new Veteriner
        {
            AdSoyad = "Dr. Iki",
            Unvan = "Hekim",
            Biyografi = "Bio",
            KullaniciId = v2User.Id,
            AktifMi = true,
            Hizmetler = new List<Hizmet> { hizmet30, hizmetOnlyVet2 }
        };

        var pet1 = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = uye1.Id };
        var pet2 = new EvcilHayvan { Ad = "Mavis", Tur = EvcilHayvanTuru.Kus, Irk = "Muhabbet", DogumTarihi = new DateOnly(2024, 1, 1), Kilo = 0.05m, SahipId = uye2.Id };

        db.AddRange(hizmet30, hizmetOnlyVet2, vet1, vet2, pet1, pet2);
        await db.SaveChangesAsync();

        // Vet1 availability:
        // Monday: 08:30-11:00 (starts before clinic 09:00 -> intersection 09:00-11:00)
        // Tuesday: 09:00-12:00 and 14:00-16:30 (lunch break 12:00-14:00)
        // Sunday: 10:00-14:00 (clinic is closed on Sunday!)
        db.VeterinerMusaitlikler.AddRange(
            new VeterinerMusaitlik { VeterinerId = vet1.Id, Gun = DayOfWeek.Monday, BaslangicSaati = new TimeOnly(8, 30), BitisSaati = new TimeOnly(11, 0) },
            new VeterinerMusaitlik { VeterinerId = vet1.Id, Gun = DayOfWeek.Tuesday, BaslangicSaati = new TimeOnly(9, 0), BitisSaati = new TimeOnly(12, 0) },
            new VeterinerMusaitlik { VeterinerId = vet1.Id, Gun = DayOfWeek.Tuesday, BaslangicSaati = new TimeOnly(14, 0), BitisSaati = new TimeOnly(16, 30) },
            new VeterinerMusaitlik { VeterinerId = vet1.Id, Gun = DayOfWeek.Sunday, BaslangicSaati = new TimeOnly(10, 0), BitisSaati = new TimeOnly(14, 0) },
            new VeterinerMusaitlik { VeterinerId = vet2.Id, Gun = DayOfWeek.Tuesday, BaslangicSaati = new TimeOnly(9, 0), BitisSaati = new TimeOnly(17, 30) }
        );
        await db.SaveChangesAsync();

        return new Fixture(conn, db, uye1.Id, uye2.Id, pet1.Id, pet2.Id, vet1.Id, vet2.Id, hizmet30.Id, hizmetOnlyVet2.Id);
    }

    private static RandevuService CreateService(AppDbContext db, string userId)
        => new(db, new FakeCurrentUser { UserId = userId, IsUye = true }, new FixedTimeProvider(FixedNow));

    [Fact]
    public async Task Olustur_PastDate_ReturnsGecmisTarih()
    {
        await using var f = await CreateFixtureAsync();
        var svc = CreateService(f.Db, f.Uye1Id);

        var res = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = FixedNow // equal to now -> not in the future
        });

        Assert.False(res.BasariliMi);
        Assert.Equal(RandevuHata.GecmisTarih, res.Hata);
    }

    [Fact]
    public async Task Olustur_ServiceNotOfferedByVet_ReturnsHizmetVerilmiyor()
    {
        await using var f = await CreateFixtureAsync();
        var svc = CreateService(f.Db, f.Uye1Id);

        var res = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.HizmetOnlyVet2Id, // Vet1 does not offer Cerrahi
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 0))
        });

        Assert.False(res.BasariliMi);
        Assert.Equal(RandevuHata.HizmetVerilmiyor, res.Hata);
    }

    [Fact]
    public async Task Olustur_ClinicClosedDay_AndOutsideClinicHours_ReturnKlinikKapali()
    {
        await using var f = await CreateFixtureAsync();
        var svc = CreateService(f.Db, f.Uye1Id);

        // Sunday is closed (even though Vet1 has a Sunday window)
        var closedDay = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Sunday.ToDateTime(new TimeOnly(10, 0))
        });
        Assert.False(closedDay.BasariliMi);
        Assert.Equal(RandevuHata.KlinikKapali, closedDay.Hata);

        // Vet2 works until 17:30 on Tuesday, but clinic closes at 17:00 -> 16:45 + 30 min = 17:15 (outside clinic hours)
        var pastClosing = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet2Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(16, 45))
        });
        Assert.False(pastClosing.BasariliMi);
        Assert.Equal(RandevuHata.KlinikKapali, pastClosing.Hata);
    }

    [Fact]
    public async Task Olustur_OutsideVetWindow_ReturnsHekimMusaitDegil()
    {
        await using var f = await CreateFixtureAsync();
        var svc = CreateService(f.Db, f.Uye1Id);

        // Vet1's morning window ends at 12:00 -> 11:45 + 30 min = 12:15 spills past window
        var spillOver = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(11, 45))
        });
        Assert.False(spillOver.BasariliMi);
        Assert.Equal(RandevuHata.HekimMusaitDegil, spillOver.Hata);

        // During lunch break 12:30-13:00
        var lunch = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(12, 30))
        });
        Assert.False(lunch.BasariliMi);
        Assert.Equal(RandevuHata.HekimMusaitDegil, lunch.Hata);
    }

    [Fact]
    public async Task Olustur_VetOverlap_IncludingPartialDurationOverlap_ReturnsHekimCakisma()
    {
        await using var f = await CreateFixtureAsync();
        var svc1 = CreateService(f.Db, f.Uye1Id);
        var svc2 = CreateService(f.Db, f.Uye2Id);

        // uye1 books Vet1 on Tuesday 10:00-10:30
        var first = await svc1.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 0))
        });
        Assert.True(first.BasariliMi);

        // uye2 tries 09:45-10:15 (partial overlap due to 30-min duration) -> HekimCakisma
        var partialBefore = await svc2.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet2Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(9, 45))
        });
        Assert.False(partialBefore.BasariliMi);
        Assert.Equal(RandevuHata.HekimCakisma, partialBefore.Hata);

        // uye2 tries 10:15-10:45 (partial overlap on tail) -> HekimCakisma
        var partialAfter = await svc2.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet2Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 15))
        });
        Assert.False(partialAfter.BasariliMi);
        Assert.Equal(RandevuHata.HekimCakisma, partialAfter.Hata);
    }

    [Fact]
    public async Task Olustur_BackToBackAppointments_AreAllowed()
    {
        await using var f = await CreateFixtureAsync();
        var svc1 = CreateService(f.Db, f.Uye1Id);
        var svc2 = CreateService(f.Db, f.Uye2Id);

        // 10:00-10:30
        var first = await svc1.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 0))
        });
        Assert.True(first.BasariliMi);

        // 10:30-11:00 (end == next start) -> ALLOWED
        var backToBack = await svc2.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet2Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 30))
        });
        Assert.True(backToBack.BasariliMi);
    }

    [Fact]
    public async Task Olustur_PetOverlap_WithDifferentVet_ReturnsHayvanCakisma()
    {
        await using var f = await CreateFixtureAsync();
        var svc = CreateService(f.Db, f.Uye1Id);

        // Pet1 with Vet1 at 10:00-10:30
        var first = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 0))
        });
        Assert.True(first.BasariliMi);

        // Same Pet1 with Vet2 at 10:15-10:45 -> HayvanCakisma
        var petConflict = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet2Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 15))
        });
        Assert.False(petConflict.BasariliMi);
        Assert.Equal(RandevuHata.HayvanCakisma, petConflict.Hata);
    }

    [Fact]
    public async Task ReddedildiAppointment_DoesNotBlockBookingOrSlotList()
    {
        await using var f = await CreateFixtureAsync();

        // Seed a rejected appointment at Tuesday 10:00-10:30
        f.Db.Randevular.Add(new Randevu
        {
            EvcilHayvanId = f.Pet2Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 0)),
            Bitis = Tuesday.ToDateTime(new TimeOnly(10, 30)),
            SureDakika = 30,
            Ucret = 600m,
            Durum = RandevuDurumu.Reddedildi,
            RedNedeni = "Iptal"
        });
        await f.Db.SaveChangesAsync();

        var svc = CreateService(f.Db, f.Uye1Id);

        // Slot 10:00 must still appear in GetUygunSaatlerAsync
        var slots = await svc.GetUygunSaatlerAsync(f.Hizmet30Id, Tuesday, f.Vet1Id);
        Assert.Single(slots);
        Assert.Contains(new TimeOnly(10, 0), slots[0].Saatler);

        // Booking at 10:00 must succeed
        var res = await svc.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 0))
        });
        Assert.True(res.BasariliMi);
    }

    [Fact]
    public async Task GetUygunSaatler_ExcludesConflictsPastTimesAndClosedDays()
    {
        await using var f = await CreateFixtureAsync();

        // Book Vet1 on Tuesday 10:00-10:30 (Bekliyor)
        f.Db.Randevular.Add(new Randevu
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 0)),
            Bitis = Tuesday.ToDateTime(new TimeOnly(10, 30)),
            SureDakika = 30,
            Ucret = 600m,
            Durum = RandevuDurumu.Bekliyor
        });
        await f.Db.SaveChangesAsync();

        var svc = CreateService(f.Db, f.Uye1Id);

        // Closed Sunday -> empty
        Assert.Empty(await svc.GetUygunSaatlerAsync(f.Hizmet30Id, Sunday));

        // Monday (FixedNow = 09:00): 09:00 is NOT > now, so first slot is 09:15; last 30-min slot before 11:00 is 10:30
        var monSlots = await svc.GetUygunSaatlerAsync(f.Hizmet30Id, Monday, f.Vet1Id);
        Assert.Single(monSlots);
        Assert.DoesNotContain(new TimeOnly(8, 30), monSlots[0].Saatler);
        Assert.DoesNotContain(new TimeOnly(9, 0), monSlots[0].Saatler);
        Assert.Equal(new TimeOnly(9, 15), monSlots[0].Saatler.First());
        Assert.Equal(new TimeOnly(10, 30), monSlots[0].Saatler.Last());

        // Tuesday for Vet1: 09:45, 10:00, 10:15 overlap with 10:00-10:30 -> excluded;
        // 09:30 (ends 10:00) and 10:30 (starts 10:30) are back-to-back -> included!
        var tueSlots = await svc.GetUygunSaatlerAsync(f.Hizmet30Id, Tuesday, f.Vet1Id);
        Assert.Single(tueSlots);
        var s = tueSlots[0].Saatler;
        Assert.Contains(new TimeOnly(9, 30), s);
        Assert.DoesNotContain(new TimeOnly(9, 45), s);
        Assert.DoesNotContain(new TimeOnly(10, 0), s);
        Assert.DoesNotContain(new TimeOnly(10, 15), s);
        Assert.Contains(new TimeOnly(10, 30), s);
        Assert.DoesNotContain(new TimeOnly(11, 45), s); // spills past 12:00

        // GetUygunHekimlerAsync for Cerrahi on Tuesday -> only Vet2
        var hekimler = await svc.GetUygunHekimlerAsync(f.HizmetOnlyVet2Id, Tuesday);
        Assert.Single(hekimler);
        Assert.Equal(f.Vet2Id, hekimler[0].VeterinerId);
    }

    [Fact]
    public async Task Owner_SnapshotPreserved_AndCanEditDeleteOnlyWhileBekliyor()
    {
        await using var f = await CreateFixtureAsync();
        var svc1 = CreateService(f.Db, f.Uye1Id);
        var svc2 = CreateService(f.Db, f.Uye2Id);

        // uye2 cannot book using uye1's pet
        var foreignPet = await svc2.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(9, 0))
        });
        Assert.False(foreignPet.BasariliMi);
        Assert.Equal(RandevuHata.Bulunamadi, foreignPet.Hata);

        // uye1 books at 09:00
        var created = await svc1.OlusturAsync(new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(9, 0)),
            SahipNotu = "Ilk kontrol"
        });
        Assert.True(created.BasariliMi);

        var row = await f.Db.Randevular.FindAsync(created.Deger);
        Assert.NotNull(row);
        Assert.Equal(RandevuDurumu.Bekliyor, row!.Durum);
        Assert.Equal(30, row.SureDakika);
        Assert.Equal(600m, row.Ucret);

        // Owner can reschedule while Bekliyor (even to 09:15 which overlaps its OWN old 09:00-09:30!)
        var edited = await svc1.GuncelleAsync(row.Id, new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(9, 15)),
            SahipNotu = "Guncellendi"
        });
        Assert.True(edited.BasariliMi);

        // Once approved (Onaylandi), owner can no longer edit or delete
        row.Durum = RandevuDurumu.Onaylandi;
        await f.Db.SaveChangesAsync();

        var editApproved = await svc1.GuncelleAsync(row.Id, new RandevuOlusturDto
        {
            EvcilHayvanId = f.Pet1Id,
            HizmetId = f.Hizmet30Id,
            VeterinerId = f.Vet1Id,
            Baslangic = Tuesday.ToDateTime(new TimeOnly(10, 0))
        });
        Assert.False(editApproved.BasariliMi);
        Assert.Equal(RandevuHata.SadeceBekliyorDuzenlenebilir, editApproved.Hata);

        var delApproved = await svc1.SilAsync(row.Id);
        Assert.False(delApproved.BasariliMi);
        Assert.Equal(RandevuHata.SadeceBekliyorDuzenlenebilir, delApproved.Hata);
    }
}
