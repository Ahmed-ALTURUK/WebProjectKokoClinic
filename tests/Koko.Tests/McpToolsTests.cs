using Koko.Web;
using Koko.Web.Data;
using Koko.Web.Mcp;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Koko.Tests;

public class McpToolsTests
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
            => Task.FromResult(Result<string>.Basari("/uploads/test.png"));
        public void Delete(string? relativePath) { }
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

    private static readonly DateTime FixedNow = new(2026, 12, 7, 9, 0, 0);

    private static async Task<(SqliteConnection Conn, AppDbContext Db, int HizmetId, int VetId)> CreateSeededAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var u1 = new ApplicationUser { Id = "u1", UserName = "u1@t.local", Email = "u1@t.local", AdSoyad = "Uye 1" };
        var u2 = new ApplicationUser { Id = "u2", UserName = "u2@t.local", Email = "u2@t.local", AdSoyad = "Uye 2" };
        var v1u = new ApplicationUser { Id = "v1", UserName = "v1@t.local", Email = "v1@t.local", AdSoyad = "Dr. Bir" };
        db.Users.AddRange(u1, u2, v1u);

        db.KlinikCalismaSaatleri.Add(new KlinikCalismaSaati
        {
            Gun = DayOfWeek.Tuesday,
            AcilisSaati = new TimeOnly(9, 0),
            KapanisSaati = new TimeOnly(17, 0),
            KapaliMi = false
        });

        var hizmet = new Hizmet { Ad = "Genel Muayene", Aciklama = "Test", SureDakika = 30, Ucret = 500m, IkonAdi = "paw", AktifMi = true };
        var vet = new Veteriner { AdSoyad = "Dr. Elif Kaya", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = v1u.Id, AktifMi = true, Hizmetler = new List<Hizmet> { hizmet } };
        var pet1 = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = u1.Id };
        var pet2 = new EvcilHayvan { Ad = "Maviş", Tur = EvcilHayvanTuru.Kus, Irk = "Muhabbet", DogumTarihi = new DateOnly(2024, 1, 1), Kilo = 0.05m, SahipId = u2.Id };
        db.AddRange(hizmet, vet, pet1, pet2);
        await db.SaveChangesAsync();

        db.VeterinerMusaitlikler.Add(new VeterinerMusaitlik
        {
            VeterinerId = vet.Id,
            Gun = DayOfWeek.Tuesday,
            BaslangicSaati = new TimeOnly(9, 0),
            BitisSaati = new TimeOnly(17, 0)
        });

        db.AsiKayitlari.AddRange(
            new AsiKaydi
            {
                EvcilHayvanId = pet1.Id,
                AsiAdi = "Kuduz Aşısı",
                YapildigiTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(-20)),
                SonrakiDozTarihi = DateOnly.FromDateTime(DateTime.Today.AddDays(345)),
                VeterinerId = vet.Id
            },
            new AsiKaydi
            {
                EvcilHayvanId = pet2.Id,
                AsiAdi = "Gizli Aşı",
                YapildigiTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(-10)),
                VeterinerId = vet.Id
            });
        await db.SaveChangesAsync();

        return (conn, db, hizmet.Id, vet.Id);
    }

    private static KokoMcpTools CreateTools(AppDbContext db, string userId)
    {
        var user = new FakeCurrentUser { UserId = userId, IsUye = true };
        var clock = new FixedTimeProvider(FixedNow);
        return new KokoMcpTools(
            new RandevuService(db, user, clock),
            new EvcilHayvanService(db, user, new NoOpFileUploadService()),
            new AsiKaydiService(db, user),
            new KlinikOkumaService(db),
            new StubLocalizer());
    }

    [Fact]
    public async Task Hayvanlarim_And_AsiTakvimi_ReturnOnlyCallersData()
    {
        var (conn, db, _, _) = await CreateSeededAsync();
        await using var _ = conn;
        await using var __ = db;

        var tools = CreateTools(db, "u1");

        var petsJson = await tools.HayvanlarimAsync();
        Assert.Contains("Pamuk", petsJson);
        Assert.DoesNotContain("Maviş", petsJson);

        // Case-insensitive match for caller's own pet
        var pamukVaccines = await tools.AsiTakvimiAsync("pamuk");
        Assert.Contains("Kuduz Aşısı", pamukVaccines);
        Assert.Contains("yaklasan", pamukVaccines);

        // Foreign pet owned by u2 -> "bulunamadı", never leaks "Gizli Aşı"
        var foreignVaccines = await tools.AsiTakvimiAsync("Maviş");
        Assert.Contains("bulunamadı", foreignVaccines);
        Assert.DoesNotContain("Gizli Aşı", foreignVaccines);
    }

    [Fact]
    public async Task RandevuOlustur_CreatesBekliyor_AndExplainsConflictReason()
    {
        var (conn, db, hizmetId, vetId) = await CreateSeededAsync();
        await using var _ = conn;
        await using var __ = db;

        var tools = CreateTools(db, "u1");

        // Create first appointment on Tuesday 2026-12-08 10:00
        var created = await tools.RandevuOlusturAsync("Pamuk", hizmetId, vetId, "2026-12-08T10:00", "MCP notu");
        Assert.Contains("\"basarili\": true", created);

        var row = await db.Randevular.SingleAsync();
        Assert.Equal(RandevuDurumu.Bekliyor, row.Durum);

        // Second overlapping booking by u2 for same vet at 10:15 -> returns HekimCakisma reason
        var toolsU2 = CreateTools(db, "u2");
        var conflict = await toolsU2.RandevuOlusturAsync("Maviş", hizmetId, vetId, "2026-12-08T10:15");
        Assert.Contains("HekimCakisma", conflict);

        // u1 trying to book for u2's pet -> "bulunamadı"
        var foreignBook = await tools.RandevuOlusturAsync("Maviş", hizmetId, vetId, "2026-12-08T14:00");
        Assert.Contains("bulunamadı", foreignBook);
    }

    [Fact]
    public async Task HizmetleriListele_And_UygunSaatler_WorkAsExpected()
    {
        var (conn, db, hizmetId, _) = await CreateSeededAsync();
        await using var _ = conn;
        await using var __ = db;

        var tools = CreateTools(db, "u1");

        var services = await tools.HizmetleriListeleAsync();
        Assert.Contains("Genel Muayene", services);

        var slots = await tools.UygunSaatlerAsync(hizmetId, "2026-12-08");
        Assert.Contains("Dr. Elif Kaya", slots);
        Assert.Contains("10:00", slots);

        var badDate = await tools.UygunSaatlerAsync(hizmetId, "not-a-date");
        Assert.Contains("Geçersiz tarih", badDate);
    }
}
