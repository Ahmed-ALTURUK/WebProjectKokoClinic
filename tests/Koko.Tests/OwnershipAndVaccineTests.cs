using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Koko.Tests;

public class OwnershipAndVaccineTests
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

    private sealed class NoOpFileUploadService : IFileUploadService
    {
        public Task<Result<string>> UploadImageAsync(IFormFile? file, string folder, string? existingPath = null)
            => Task.FromResult(Result<string>.Basari($"/uploads/{folder}/fake.png"));

        public void Delete(string? relativePath) { }
    }

    private static async Task<(SqliteConnection Conn, AppDbContext Db, SeedIds Ids)> CreateSeededDbAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var uye1 = new ApplicationUser { Id = "uye-1", UserName = "uye1@t.local", Email = "uye1@t.local", AdSoyad = "Uye Bir" };
        var uye2 = new ApplicationUser { Id = "uye-2", UserName = "uye2@t.local", Email = "uye2@t.local", AdSoyad = "Uye Iki" };
        var vet1User = new ApplicationUser { Id = "vet-u1", UserName = "vet1@t.local", Email = "vet1@t.local", AdSoyad = "Dr. Bir" };
        var vet2User = new ApplicationUser { Id = "vet-u2", UserName = "vet2@t.local", Email = "vet2@t.local", AdSoyad = "Dr. Iki" };
        var adminUser = new ApplicationUser { Id = "admin-1", UserName = "admin@t.local", Email = "admin@t.local", AdSoyad = "Admin" };
        db.Users.AddRange(uye1, uye2, vet1User, vet2User, adminUser);

        var vet1 = new Veteriner { AdSoyad = "Dr. Bir", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = vet1User.Id, AktifMi = true };
        var vet2 = new Veteriner { AdSoyad = "Dr. Iki", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = vet2User.Id, AktifMi = true };
        var hizmet = new Hizmet { Ad = "Muayene", Aciklama = "Test", SureDakika = 20, Ucret = 500m, IkonAdi = "paw", AktifMi = true };

        var pet1 = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 5, 1), Kilo = 4.2m, SahipId = uye1.Id };
        var pet2 = new EvcilHayvan { Ad = "Mavis", Tur = EvcilHayvanTuru.Kus, Irk = "Muhabbet", DogumTarihi = new DateOnly(2024, 1, 10), Kilo = 0.05m, SahipId = uye2.Id };

        db.AddRange(vet1, vet2, hizmet, pet1, pet2);
        await db.SaveChangesAsync();

        // pet1 has an appointment with vet1 (NOT vet2); pet2 has an appointment with vet2 (NOT vet1)
        var r1 = new Randevu
        {
            EvcilHayvanId = pet1.Id,
            HizmetId = hizmet.Id,
            VeterinerId = vet1.Id,
            Baslangic = DateTime.Today.AddDays(-2).AddHours(10),
            Bitis = DateTime.Today.AddDays(-2).AddHours(10).AddMinutes(20),
            SureDakika = 20,
            Ucret = 500m,
            Durum = RandevuDurumu.Tamamlandi
        };
        var r2 = new Randevu
        {
            EvcilHayvanId = pet2.Id,
            HizmetId = hizmet.Id,
            VeterinerId = vet2.Id,
            Baslangic = DateTime.Today.AddDays(2).AddHours(11),
            Bitis = DateTime.Today.AddDays(2).AddHours(11).AddMinutes(20),
            SureDakika = 20,
            Ucret = 500m,
            Durum = RandevuDurumu.Bekliyor
        };
        db.Randevular.AddRange(r1, r2);

        var asi1 = new AsiKaydi
        {
            EvcilHayvanId = pet1.Id,
            AsiAdi = "Kuduz",
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(-30)),
            SonrakiDozTarihi = DateOnly.FromDateTime(DateTime.Today.AddDays(335)),
            VeterinerId = vet1.Id
        };
        var asi2 = new AsiKaydi
        {
            EvcilHayvanId = pet2.Id,
            AsiAdi = "Karma",
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(-10)),
            VeterinerId = vet2.Id
        };
        db.AsiKayitlari.AddRange(asi1, asi2);
        await db.SaveChangesAsync();

        return (conn, db, new SeedIds(uye1.Id, uye2.Id, vet1.Id, vet2.Id, adminUser.Id, pet1.Id, pet2.Id, asi1.Id, asi2.Id));
    }

    private sealed record SeedIds(
        string Uye1Id, string Uye2Id, int Vet1Id, int Vet2Id, string AdminId,
        int Pet1Id, int Pet2Id, int Asi1Id, int Asi2Id);

    [Fact]
    public async Task Member_CannotViewEditOrDelete_AnotherMembersPet()
    {
        var (conn, db, ids) = await CreateSeededDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var uye1 = new FakeCurrentUser { UserId = ids.Uye1Id, IsUye = true };
        var svc = new EvcilHayvanService(db, uye1, new NoOpFileUploadService());

        // List only returns uye1's pet
        var list = await svc.ListeleBenimAsync();
        Assert.Single(list);
        Assert.Equal("Pamuk", list[0].Ad);

        // Accessing uye2's pet (Pet2Id) returns null / Bulunamadi
        Assert.Null(await svc.GetDetayAsync(ids.Pet2Id));
        Assert.Null(await svc.GetFormAsync(ids.Pet2Id));
        Assert.Null(await svc.GetKartAsync(ids.Pet2Id));

        var editRes = await svc.GuncelleAsync(ids.Pet2Id, new EvcilHayvanFormViewModel
        {
            Ad = "Hack",
            Tur = EvcilHayvanTuru.Kus,
            Irk = "Test",
            DogumTarihi = DateOnly.FromDateTime(DateTime.Today.AddYears(-1)),
            Kilo = 1m
        });
        Assert.False(editRes.BasariliMi);
        Assert.Equal(EvcilHayvanHata.Bulunamadi, editRes.Hata);

        var delRes = await svc.SilAsync(ids.Pet2Id);
        Assert.False(delRes.BasariliMi);
        Assert.Equal(EvcilHayvanHata.Bulunamadi, delRes.Hata);
    }

    [Fact]
    public async Task Member_PetValidation_BlocksFutureBirthDate_AndDeleteWithAppointments()
    {
        var (conn, db, ids) = await CreateSeededDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var uye1 = new FakeCurrentUser { UserId = ids.Uye1Id, IsUye = true };
        var svc = new EvcilHayvanService(db, uye1, new NoOpFileUploadService());

        var futureRes = await svc.OlusturAsync(new EvcilHayvanFormViewModel
        {
            Ad = "Gelecek",
            Tur = EvcilHayvanTuru.Kedi,
            Irk = "Tekir",
            DogumTarihi = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            Kilo = 2m
        });
        Assert.False(futureRes.BasariliMi);
        Assert.Equal(EvcilHayvanHata.GelecekDogumTarihi, futureRes.Hata);

        // Pet1 has a seeded appointment -> cannot delete
        var delWithAppt = await svc.SilAsync(ids.Pet1Id);
        Assert.False(delWithAppt.BasariliMi);
        Assert.Equal(EvcilHayvanHata.RandevusuVarSilinemez, delWithAppt.Hata);
    }

    [Fact]
    public async Task Vet_CannotManageVaccine_ForUnrelatedPet_ButCanForOwnPatient()
    {
        var (conn, db, ids) = await CreateSeededDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var vet1 = new FakeCurrentUser { UserId = "vet-u1", IsVeteriner = true, VeterinerId = ids.Vet1Id };
        var svc = new AsiKaydiService(db, vet1);

        // Vet1's list only contains pet1's vaccine, not pet2's
        var list = await svc.ListeleYonetimAsync(null, null, 1);
        Assert.Single(list.Items);
        Assert.Equal(ids.Asi1Id, list.Items[0].Id);

        // Vet1 cannot add vaccine to pet2 (no appointment with vet1)
        var addUnrelated = await svc.OlusturAsync(new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet2Id,
            AsiAdi = "Izinsiz",
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(-1))
        });
        Assert.False(addUnrelated.BasariliMi);
        Assert.Equal(AsiHata.Bulunamadi, addUnrelated.Hata);

        // Vet1 cannot edit or delete pet2's vaccine
        Assert.Null(await svc.GetEditFormAsync(ids.Asi2Id));
        var editUnrelated = await svc.GuncelleAsync(ids.Asi2Id, new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet2Id,
            AsiAdi = "Izinsiz",
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(-1))
        });
        Assert.False(editUnrelated.BasariliMi);
        Assert.Equal(AsiHata.Bulunamadi, editUnrelated.Hata);

        var delUnrelated = await svc.SilAsync(ids.Asi2Id);
        Assert.False(delUnrelated.BasariliMi);
        Assert.Equal(AsiHata.Bulunamadi, delUnrelated.Hata);

        // Vet1 CAN add a vaccine to pet1, and VeterinerId is automatically assigned to vet1
        var addOwn = await svc.OlusturAsync(new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet1Id,
            AsiAdi = "Losemi",
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today),
            SonrakiDozTarihi = DateOnly.FromDateTime(DateTime.Today.AddDays(365)),
            VeterinerId = ids.Vet2Id // vet cannot spoof another vet's id
        });
        Assert.True(addOwn.BasariliMi);

        var saved = await db.AsiKayitlari.FindAsync(addOwn.Deger);
        Assert.NotNull(saved);
        Assert.Equal(ids.Vet1Id, saved!.VeterinerId);
    }

    [Fact]
    public async Task Owner_IsReadOnlyForVaccines_AndCannotReadOtherOwnersPetVaccines()
    {
        var (conn, db, ids) = await CreateSeededDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var uye1 = new FakeCurrentUser { UserId = ids.Uye1Id, IsUye = true };
        var svc = new AsiKaydiService(db, uye1);

        // Can read own pet's vaccines
        var ownVaccines = await svc.GetHayvanAsilariAsync(ids.Pet1Id);
        Assert.NotNull(ownVaccines);
        Assert.Single(ownVaccines!);

        // Cannot read another member's pet vaccines
        Assert.Null(await svc.GetHayvanAsilariAsync(ids.Pet2Id));

        // Cannot create, edit, or delete any vaccine
        var createRes = await svc.OlusturAsync(new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet1Id,
            AsiAdi = "Kendi",
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today)
        });
        Assert.False(createRes.BasariliMi);
        Assert.Equal(AsiHata.Bulunamadi, createRes.Hata);

        var editRes = await svc.GuncelleAsync(ids.Asi1Id, new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet1Id,
            AsiAdi = "Degistir",
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today)
        });
        Assert.False(editRes.BasariliMi);
        Assert.Equal(AsiHata.Bulunamadi, editRes.Hata);

        var delRes = await svc.SilAsync(ids.Asi1Id);
        Assert.False(delRes.BasariliMi);
        Assert.Equal(AsiHata.Bulunamadi, delRes.Hata);
    }

    [Fact]
    public async Task Vaccine_DateValidation_RejectsFutureDate_AndNextDoseNotAfterDate()
    {
        var (conn, db, ids) = await CreateSeededDbAsync();
        await using var _ = conn;
        await using var __ = db;

        var admin = new FakeCurrentUser { UserId = ids.AdminId, IsAdmin = true };
        var svc = new AsiKaydiService(db, admin);
        var today = DateOnly.FromDateTime(DateTime.Today);

        // Future YapildigiTarih -> GelecekYapildigiTarih
        var futureRes = await svc.OlusturAsync(new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet1Id,
            AsiAdi = "Gelecek",
            YapildigiTarih = today.AddDays(1)
        });
        Assert.False(futureRes.BasariliMi);
        Assert.Equal(AsiHata.GelecekYapildigiTarih, futureRes.Hata);

        // SonrakiDozTarihi == YapildigiTarih -> SonrakiDozOnceOlamaz
        var sameDayRes = await svc.OlusturAsync(new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet1Id,
            AsiAdi = "AyniGun",
            YapildigiTarih = today,
            SonrakiDozTarihi = today
        });
        Assert.False(sameDayRes.BasariliMi);
        Assert.Equal(AsiHata.SonrakiDozOnceOlamaz, sameDayRes.Hata);

        // SonrakiDozTarihi < YapildigiTarih -> SonrakiDozOnceOlamaz
        var earlierRes = await svc.OlusturAsync(new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet1Id,
            AsiAdi = "OncekiGun",
            YapildigiTarih = today,
            SonrakiDozTarihi = today.AddDays(-5)
        });
        Assert.False(earlierRes.BasariliMi);
        Assert.Equal(AsiHata.SonrakiDozOnceOlamaz, earlierRes.Hata);

        // SonrakiDozTarihi == null -> allowed
        var nullNextRes = await svc.OlusturAsync(new AsiKaydiFormViewModel
        {
            EvcilHayvanId = ids.Pet2Id,
            AsiAdi = "TekDoz",
            YapildigiTarih = today,
            SonrakiDozTarihi = null
        });
        Assert.True(nullNextRes.BasariliMi);
    }
}
