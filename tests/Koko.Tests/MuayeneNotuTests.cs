using Koko.Web.Data;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Koko.Tests;

public class MuayeneNotuTests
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

    private sealed record Fixture(
        SqliteConnection Conn,
        AppDbContext Db,
        int Vet1Id,
        int Vet2Id,
        int TamamlandiId,
        int OnaylandiId) : IAsyncDisposable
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
        var u2 = new ApplicationUser { Id = "u2", UserName = "u2@t.local", Email = "u2@t.local", AdSoyad = "Uye 2" };
        var v1u = new ApplicationUser { Id = "v1", UserName = "v1@t.local", Email = "v1@t.local", AdSoyad = "Dr. Bir" };
        var v2u = new ApplicationUser { Id = "v2", UserName = "v2@t.local", Email = "v2@t.local", AdSoyad = "Dr. Iki" };
        db.Users.AddRange(u1, u2, v1u, v2u);

        var vet1 = new Veteriner { AdSoyad = "Dr. Bir", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = v1u.Id, AktifMi = true };
        var vet2 = new Veteriner { AdSoyad = "Dr. Iki", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = v2u.Id, AktifMi = true };
        var hizmet = new Hizmet { Ad = "Muayene", Aciklama = "Genel", SureDakika = 30, Ucret = 500m, IkonAdi = "paw", AktifMi = true };
        var pet1 = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = u1.Id };
        db.AddRange(vet1, vet2, hizmet, pet1);
        await db.SaveChangesAsync();

        var rDone = new Randevu
        {
            EvcilHayvanId = pet1.Id,
            HizmetId = hizmet.Id,
            VeterinerId = vet1.Id,
            Baslangic = DateTime.Today.AddDays(-1).AddHours(10),
            Bitis = DateTime.Today.AddDays(-1).AddHours(10).AddMinutes(30),
            SureDakika = 30,
            Ucret = 500m,
            Durum = RandevuDurumu.Tamamlandi
        };
        var rApproved = new Randevu
        {
            EvcilHayvanId = pet1.Id,
            HizmetId = hizmet.Id,
            VeterinerId = vet1.Id,
            Baslangic = DateTime.Today.AddDays(1).AddHours(10),
            Bitis = DateTime.Today.AddDays(1).AddHours(10).AddMinutes(30),
            SureDakika = 30,
            Ucret = 500m,
            Durum = RandevuDurumu.Onaylandi
        };
        db.Randevular.AddRange(rDone, rApproved);
        await db.SaveChangesAsync();

        return new Fixture(conn, db, vet1.Id, vet2.Id, rDone.Id, rApproved.Id);
    }

    [Fact]
    public async Task Note_AllowedOnlyForTamamlandi_AndOnlyByAppointmentsVet()
    {
        await using var f = await CreateFixtureAsync();

        var vet1Svc = new MuayeneNotuService(f.Db, new FakeCurrentUser { UserId = "v1", IsVeteriner = true, VeterinerId = f.Vet1Id });
        var vet2Svc = new MuayeneNotuService(f.Db, new FakeCurrentUser { UserId = "v2", IsVeteriner = true, VeterinerId = f.Vet2Id });
        var adminSvc = new MuayeneNotuService(f.Db, new FakeCurrentUser { UserId = "a1", IsAdmin = true });

        // Non-Tamamlandi appointment -> SadeceTamamlananRandevu
        var nonCompleted = await vet1Svc.KaydetAsync(new MuayeneNotuFormViewModel
        {
            RandevuId = f.OnaylandiId,
            Bulgular = "Ates yok",
            Tani = "Saglikli",
            Tedavi = "Takip"
        });
        Assert.False(nonCompleted.BasariliMi);
        Assert.Equal(MuayeneNotuHata.SadeceTamamlananRandevu, nonCompleted.Hata);

        // Different vet -> Bulunamadi
        var wrongVet = await vet2Svc.KaydetAsync(new MuayeneNotuFormViewModel
        {
            RandevuId = f.TamamlandiId,
            Bulgular = "Test",
            Tani = "Test",
            Tedavi = "Test"
        });
        Assert.False(wrongVet.BasariliMi);
        Assert.Equal(MuayeneNotuHata.Bulunamadi, wrongVet.Hata);

        // Admin cannot create/edit clinical notes -> Yetkisiz
        var adminCreate = await adminSvc.KaydetAsync(new MuayeneNotuFormViewModel
        {
            RandevuId = f.TamamlandiId,
            Bulgular = "Test",
            Tani = "Test",
            Tedavi = "Test"
        });
        Assert.False(adminCreate.BasariliMi);
        Assert.Equal(MuayeneNotuHata.Yetkisiz, adminCreate.Hata);

        // Appointment's vet CAN create and then update the note on Tamamlandi
        var created = await vet1Svc.KaydetAsync(new MuayeneNotuFormViewModel
        {
            RandevuId = f.TamamlandiId,
            Bulgular = "Normal muayene",
            Tani = "Saglikli",
            Tedavi = "Yillik kontrol"
        });
        Assert.True(created.BasariliMi);

        var updated = await vet1Svc.KaydetAsync(new MuayeneNotuFormViewModel
        {
            RandevuId = f.TamamlandiId,
            Bulgular = "Normal muayene (guncel)",
            Tani = "Saglikli",
            Tedavi = "Vitamin"
        });
        Assert.True(updated.BasariliMi);
        Assert.Equal(created.Deger, updated.Deger);
    }

    [Fact]
    public async Task OwnerCanReadOwnNote_OtherMemberCannot_AndAdminCanViewAndDelete()
    {
        await using var f = await CreateFixtureAsync();

        var vet1Svc = new MuayeneNotuService(f.Db, new FakeCurrentUser { UserId = "v1", IsVeteriner = true, VeterinerId = f.Vet1Id });
        Assert.True((await vet1Svc.KaydetAsync(new MuayeneNotuFormViewModel
        {
            RandevuId = f.TamamlandiId,
            Bulgular = "Kulak temiz",
            Tani = "Saglikli",
            Tedavi = "Yok"
        })).BasariliMi);

        var owner1Svc = new MuayeneNotuService(f.Db, new FakeCurrentUser { UserId = "u1", IsUye = true });
        var owner2Svc = new MuayeneNotuService(f.Db, new FakeCurrentUser { UserId = "u2", IsUye = true });
        var adminSvc = new MuayeneNotuService(f.Db, new FakeCurrentUser { UserId = "a1", IsAdmin = true });

        Assert.NotNull(await owner1Svc.GetDetayByRandevuAsync(f.TamamlandiId));
        Assert.Null(await owner2Svc.GetDetayByRandevuAsync(f.TamamlandiId));

        // Vet cannot delete note -> Yetkisiz
        Assert.Equal(MuayeneNotuHata.Yetkisiz, (await vet1Svc.SilAsync(f.TamamlandiId)).Hata);

        // Admin CAN view and delete
        Assert.NotNull(await adminSvc.GetDetayByRandevuAsync(f.TamamlandiId));
        Assert.True((await adminSvc.SilAsync(f.TamamlandiId)).BasariliMi);
        Assert.Null(await adminSvc.GetDetayByRandevuAsync(f.TamamlandiId));
    }
}
