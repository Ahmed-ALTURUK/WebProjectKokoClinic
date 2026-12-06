using Koko.Web.Data;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels.Admin;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Koko.Tests;

public class VeterinerMusaitlikServiceTests
{
    private static async Task<(SqliteConnection Conn, AppDbContext Db, int Vet1Id, int Vet2Id)> CreateDbWithVetsAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var u1 = new ApplicationUser { Id = "vu1", UserName = "v1@t.local", Email = "v1@t.local", AdSoyad = "Vet 1" };
        var u2 = new ApplicationUser { Id = "vu2", UserName = "v2@t.local", Email = "v2@t.local", AdSoyad = "Vet 2" };
        db.Users.AddRange(u1, u2);

        var vet1 = new Veteriner { AdSoyad = "Dr. Bir", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = u1.Id, AktifMi = true };
        var vet2 = new Veteriner { AdSoyad = "Dr. Iki", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = u2.Id, AktifMi = true };
        db.Veterinerler.AddRange(vet1, vet2);
        await db.SaveChangesAsync();

        return (conn, db, vet1.Id, vet2.Id);
    }

    [Theory]
    [InlineData(14, 0, 12, 0)] // start > end
    [InlineData(10, 0, 10, 0)] // start == end
    public async Task OlusturAsync_StartNotBeforeEnd_ReturnsGecersizSaatAraligi(int sH, int sM, int eH, int eM)
    {
        var (conn, db, vet1Id, _) = await CreateDbWithVetsAsync();
        await using var _ = conn;
        await using var __ = db;

        var service = new VeterinerMusaitlikService(db);
        var res = await service.OlusturAsync(new MusaitlikFormViewModel
        {
            VeterinerId = vet1Id,
            Gun = DayOfWeek.Monday,
            BaslangicSaati = new TimeOnly(sH, sM),
            BitisSaati = new TimeOnly(eH, eM)
        });

        Assert.False(res.BasariliMi);
        Assert.Equal(YonetimHata.GecersizSaatAraligi, res.Hata);
    }

    [Fact]
    public async Task OlusturAsync_OverlappingSameVetAndDay_ReturnsMusaitlikCakisma()
    {
        var (conn, db, vet1Id, vet2Id) = await CreateDbWithVetsAsync();
        await using var _ = conn;
        await using var __ = db;

        var service = new VeterinerMusaitlikService(db);
        var first = await service.OlusturAsync(new MusaitlikFormViewModel
        {
            VeterinerId = vet1Id,
            Gun = DayOfWeek.Monday,
            BaslangicSaati = new TimeOnly(9, 0),
            BitisSaati = new TimeOnly(13, 0)
        });
        Assert.True(first.BasariliMi);

        // Partial overlap on same vet + same day -> must fail
        var overlap = await service.OlusturAsync(new MusaitlikFormViewModel
        {
            VeterinerId = vet1Id,
            Gun = DayOfWeek.Monday,
            BaslangicSaati = new TimeOnly(12, 0),
            BitisSaati = new TimeOnly(15, 0)
        });
        Assert.False(overlap.BasariliMi);
        Assert.Equal(YonetimHata.MusaitlikCakisma, overlap.Hata);

        // Back-to-back (13:00-17:00) on same vet + same day -> allowed
        var backToBack = await service.OlusturAsync(new MusaitlikFormViewModel
        {
            VeterinerId = vet1Id,
            Gun = DayOfWeek.Monday,
            BaslangicSaati = new TimeOnly(13, 0),
            BitisSaati = new TimeOnly(17, 0)
        });
        Assert.True(backToBack.BasariliMi);

        // Same hours on a DIFFERENT vet -> allowed
        var otherVet = await service.OlusturAsync(new MusaitlikFormViewModel
        {
            VeterinerId = vet2Id,
            Gun = DayOfWeek.Monday,
            BaslangicSaati = new TimeOnly(9, 0),
            BitisSaati = new TimeOnly(13, 0)
        });
        Assert.True(otherVet.BasariliMi);
    }

    [Fact]
    public async Task GuncelleAsync_IgnoresSelf_ButRejectsOverlapWithOtherWindow()
    {
        var (conn, db, vet1Id, _) = await CreateDbWithVetsAsync();
        await using var _ = conn;
        await using var __ = db;

        var service = new VeterinerMusaitlikService(db);
        var w1 = await service.OlusturAsync(new MusaitlikFormViewModel
        {
            VeterinerId = vet1Id,
            Gun = DayOfWeek.Tuesday,
            BaslangicSaati = new TimeOnly(9, 0),
            BitisSaati = new TimeOnly(12, 0)
        });
        var w2 = await service.OlusturAsync(new MusaitlikFormViewModel
        {
            VeterinerId = vet1Id,
            Gun = DayOfWeek.Tuesday,
            BaslangicSaati = new TimeOnly(14, 0),
            BitisSaati = new TimeOnly(17, 0)
        });

        // Adjusting w1 slightly (09:30-12:30) does not overlap w2 -> OK
        var okEdit = await service.GuncelleAsync(w1.Deger, new MusaitlikFormViewModel
        {
            VeterinerId = vet1Id,
            Gun = DayOfWeek.Tuesday,
            BaslangicSaati = new TimeOnly(9, 30),
            BitisSaati = new TimeOnly(12, 30)
        });
        Assert.True(okEdit.BasariliMi);

        // Extending w1 into w2 (09:30-15:00) -> overlap!
        var badEdit = await service.GuncelleAsync(w1.Deger, new MusaitlikFormViewModel
        {
            VeterinerId = vet1Id,
            Gun = DayOfWeek.Tuesday,
            BaslangicSaati = new TimeOnly(9, 30),
            BitisSaati = new TimeOnly(15, 0)
        });
        Assert.False(badEdit.BasariliMi);
        Assert.Equal(YonetimHata.MusaitlikCakisma, badEdit.Hata);
    }
}
