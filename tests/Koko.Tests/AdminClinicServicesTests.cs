using Koko.Web.Data;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels.Admin;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Koko.Tests;

public class AdminClinicServicesTests
{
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
    public async Task Hizmet_SilVeyaPasifYap_DeactivatesWhenAppointmentsExist_DeletesOtherwise()
    {
        var (conn, db) = await CreateDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var user = new ApplicationUser { Id = "u1", UserName = "u1@t.local", Email = "u1@t.local", AdSoyad = "Uye" };
        var vetUser = new ApplicationUser { Id = "v1", UserName = "v1@t.local", Email = "v1@t.local", AdSoyad = "Vet" };
        db.Users.AddRange(user, vetUser);

        var vet = new Veteriner { AdSoyad = "Dr. A", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = vetUser.Id, AktifMi = true };
        var pet = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = user.Id };
        var hizmetWithAppt = new Hizmet { Ad = "Muayene", Aciklama = "Test", SureDakika = 20, Ucret = 500m, IkonAdi = "paw", AktifMi = true };
        var hizmetUnused = new Hizmet { Ad = "Gecici", Aciklama = "Test", SureDakika = 20, Ucret = 100m, IkonAdi = "paw", AktifMi = true };
        db.AddRange(vet, pet, hizmetWithAppt, hizmetUnused);
        await db.SaveChangesAsync();

        db.Randevular.Add(new Randevu
        {
            EvcilHayvanId = pet.Id,
            HizmetId = hizmetWithAppt.Id,
            VeterinerId = vet.Id,
            Baslangic = DateTime.Today.AddDays(1).AddHours(10),
            Bitis = DateTime.Today.AddDays(1).AddHours(10).AddMinutes(20),
            SureDakika = 20,
            Ucret = 500m
        });
        await db.SaveChangesAsync();

        var service = new HizmetYonetimService(db);

        // Rule 9: has appointment -> deactivated, NOT deleted
        var softResult = await service.SilVeyaPasifYapAsync(hizmetWithAppt.Id);
        Assert.True(softResult.BasariliMi);
        Assert.False(softResult.Deger); // false = deactivated
        var stillExists = await db.Hizmetler.AsNoTracking().SingleAsync(h => h.Id == hizmetWithAppt.Id);
        Assert.False(stillExists.AktifMi);

        // No appointments -> hard-deleted
        var hardResult = await service.SilVeyaPasifYapAsync(hizmetUnused.Id);
        Assert.True(hardResult.BasariliMi);
        Assert.True(hardResult.Deger); // true = deleted
        Assert.False(await db.Hizmetler.AnyAsync(h => h.Id == hizmetUnused.Id));
    }

    [Fact]
    public async Task Uzmanlik_DuplicateName_IsRejected()
    {
        var (conn, db) = await CreateDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var service = new UzmanlikYonetimService(db);
        var first = await service.OlusturAsync(new UzmanlikFormViewModel { Ad = "Cerrahi" });
        Assert.True(first.BasariliMi);

        var dup = await service.OlusturAsync(new UzmanlikFormViewModel { Ad = "cerrahi" });
        Assert.False(dup.BasariliMi);
        Assert.Equal(YonetimHata.AyniAdMevcut, dup.Hata);
    }

    [Fact]
    public async Task CalismaSaatleri_OpenDayWithStartAfterEnd_IsRejected()
    {
        var (conn, db) = await CreateDbAsync();
        await using var _ = conn;
        await using var __ = db;

        db.KlinikCalismaSaatleri.Add(new KlinikCalismaSaati
        {
            Gun = DayOfWeek.Monday,
            AcilisSaati = new TimeOnly(9, 0),
            KapanisSaati = new TimeOnly(18, 0),
            KapaliMi = false
        });
        await db.SaveChangesAsync();

        var service = new KlinikAyarService(db);
        var res = await service.GuncelleCalismaSaatleriAsync(new List<CalismaSaatiEditItemViewModel>
        {
            new() { Gun = DayOfWeek.Monday, AcilisSaati = new TimeOnly(19, 0), KapanisSaati = new TimeOnly(10, 0), KapaliMi = false }
        });

        Assert.False(res.BasariliMi);
        Assert.Equal(YonetimHata.GecersizSaatAraligi, res.Hata);
    }
}
