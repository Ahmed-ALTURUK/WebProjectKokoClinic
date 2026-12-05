using Koko.Web.Data;
using Koko.Web.Data.Seed;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Koko.Tests;

public class DbSeederTests
{
    [Fact]
    public async Task SeedAsync_RunTwiceOnSqliteInMemory_CreatesExpectedDataWithoutDuplicates()
    {
        // Keep a single SQLite in-memory connection open for the whole test.
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Seed:AdminEmail"] = "admin@test.local",
                ["Seed:AdminPassword"] = "sau",
                ["Seed:VetPassword"] = "sau",
                ["Seed:MemberPassword"] = "sau"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(config);
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 3;
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        await using var provider = services.BuildServiceProvider();

        // Run the seeder TWICE in separate scopes (simulates two app startups).
        using (var scope1 = provider.CreateScope())
        {
            await DbSeeder.SeedAsync(scope1.ServiceProvider);
        }

        using (var scope2 = provider.CreateScope())
        {
            await DbSeeder.SeedAsync(scope2.ServiceProvider);
        }

        // Verify exact counts: no table should have duplicate rows.
        using var verifyScope = provider.CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.Equal(3, await db.Roles.CountAsync());
        Assert.Equal(6, await db.Users.CountAsync()); // 1 admin + 3 vets + 2 members
        Assert.Equal(1, await db.KlinikBilgiler.CountAsync());
        Assert.Equal(7, await db.KlinikCalismaSaatleri.CountAsync());
        Assert.Equal(5, await db.Hizmetler.CountAsync());
        Assert.Equal(4, await db.UzmanlikAlanlari.CountAsync());
        Assert.Equal(3, await db.Veterinerler.CountAsync());
        Assert.Equal(3, await db.EvcilHayvanlar.CountAsync());
        Assert.Equal(3, await db.AsiKayitlari.CountAsync());
        Assert.Equal(6, await db.Randevular.CountAsync());
        Assert.Equal(1, await db.MuayeneNotlari.CountAsync());
        Assert.Equal(3, await db.BlogYazilari.CountAsync());
        Assert.Equal(5, await db.Sssler.CountAsync());
        Assert.Equal(4, await db.MusteriYorumlari.CountAsync());
        Assert.Equal(6, await db.GaleriFotolar.CountAsync());

        // Also check key business invariants of the seed data:
        var today = DateOnly.FromDateTime(DateTime.Today);
        var pamukHasUpcomingDose = await db.AsiKayitlari
            .AnyAsync(a => a.EvcilHayvan!.Ad == "Pamuk" && a.SonrakiDozTarihi > today);
        Assert.True(pamukHasUpcomingDose);

        var statuses = await db.Randevular.Select(r => r.Durum).Distinct().ToListAsync();
        Assert.Contains(RandevuDurumu.Bekliyor, statuses);
        Assert.Contains(RandevuDurumu.Onaylandi, statuses);
        Assert.Contains(RandevuDurumu.Reddedildi, statuses);
        Assert.Contains(RandevuDurumu.Tamamlandi, statuses);
    }
}
