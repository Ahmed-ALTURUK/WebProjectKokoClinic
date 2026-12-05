using Koko.Web.Data;
using Koko.Web.Services;
using Koko.Web.ViewModels;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Koko.Tests;

public class IletisimServiceTests
{
    [Fact]
    public async Task GonderAsync_ValidForm_SavesMessageUnread()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new IletisimService(db);
        var result = await service.GonderAsync(new IletisimFormViewModel
        {
            AdSoyad = "  Mehmet Kaya  ",
            Eposta = "mehmet@example.com",
            Konu = "Randevu bilgisi",
            Mesaj = "Cumartesi günü açık mısınız?"
        });

        Assert.True(result.BasariliMi);
        var saved = await db.IletisimMesajlari.SingleAsync();
        Assert.Equal("Mehmet Kaya", saved.AdSoyad);
        Assert.False(saved.OkunduMu);
    }

    [Fact]
    public async Task GonderAsync_InvalidEmail_ReturnsFailureAndDoesNotSave()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new IletisimService(db);
        var result = await service.GonderAsync(new IletisimFormViewModel
        {
            AdSoyad = "Mehmet Kaya",
            Eposta = "not-an-email",
            Konu = "Konu",
            Mesaj = "Mesaj"
        });

        Assert.False(result.BasariliMi);
        Assert.Equal(0, await db.IletisimMesajlari.CountAsync());
    }
}
