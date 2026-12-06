using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Koko.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Koko.Tests;

public class VeterinerServiceTests
{
    private static async Task<(SqliteConnection Conn, ServiceProvider Provider)> CreateServicesAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(conn));
        services.AddIdentityCore<ApplicationUser>(o =>
            {
                o.Password.RequiredLength = 3;
                o.Password.RequireDigit = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireLowercase = false;
                o.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();
        services.AddSingleton<IFileUploadService, NoOpFileUploadService>();
        services.AddScoped<IVeterinerService, VeterinerService>();

        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var r in Roles.All)
        {
            await roleManager.CreateAsync(new IdentityRole(r));
        }

        return (conn, provider);
    }

    [Fact]
    public async Task OlusturAsync_CreatesUserWithVeterinerRole_AndVetRowWithRelations()
    {
        var (conn, provider) = await CreateServicesAsync();
        await using var _ = conn;
        await using var __ = provider;

        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var service = scope.ServiceProvider.GetRequiredService<IVeterinerService>();

        var u1 = new UzmanlikAlani { Ad = "Cerrahi" };
        var h1 = new Hizmet { Ad = "Muayene", Aciklama = "Test", SureDakika = 20, Ucret = 500m, IkonAdi = "paw", AktifMi = true };
        db.AddRange(u1, h1);
        await db.SaveChangesAsync();

        var res = await service.OlusturAsync(new VeterinerCreateViewModel
        {
            AdSoyad = "Dr. Can Öztürk",
            Eposta = "can@koko.local",
            IlkSifre = "sau",
            Unvan = "Cerrahi Uzmanı",
            Biyografi = "Deneyimli veteriner hekim.",
            SeciliUzmanlikIdler = new List<int> { u1.Id },
            SeciliHizmetIdler = new List<int> { h1.Id }
        });

        Assert.True(res.BasariliMi);
        var user = await userManager.FindByEmailAsync("can@koko.local");
        Assert.NotNull(user);
        Assert.True(await userManager.IsInRoleAsync(user!, Roles.Veteriner));
        Assert.True(await userManager.CheckPasswordAsync(user!, "sau"));

        var vet = await db.Veterinerler
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Hizmetler)
            .SingleAsync(v => v.Id == res.Deger);
        Assert.Equal(user!.Id, vet.KullaniciId);
        Assert.Single(vet.UzmanlikAlanlari);
        Assert.Single(vet.Hizmetler);
    }

    [Fact]
    public async Task SilVeyaPasifYapAsync_DeactivatesWhenHasAppointments_DeletesWhenNoHistory()
    {
        var (conn, provider) = await CreateServicesAsync();
        await using var _ = conn;
        await using var __ = provider;

        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var service = scope.ServiceProvider.GetRequiredService<IVeterinerService>();

        var hizmet = new Hizmet { Ad = "Muayene", Aciklama = "Test", SureDakika = 20, Ucret = 500m, IkonAdi = "paw", AktifMi = true };
        var owner = new ApplicationUser { UserName = "o@t.local", Email = "o@t.local", AdSoyad = "Sahip" };
        await userManager.CreateAsync(owner, "sau");
        db.Hizmetler.Add(hizmet);
        await db.SaveChangesAsync();

        var pet = new EvcilHayvan { Ad = "Pamuk", Tur = EvcilHayvanTuru.Kedi, Irk = "Tekir", DogumTarihi = new DateOnly(2023, 1, 1), Kilo = 4m, SahipId = owner.Id };
        db.EvcilHayvanlar.Add(pet);
        await db.SaveChangesAsync();

        var vWithAppt = await service.OlusturAsync(new VeterinerCreateViewModel
        {
            AdSoyad = "Dr. Tarihli",
            Eposta = "tarihli@koko.local",
            IlkSifre = "sau",
            Unvan = "Hekim",
            Biyografi = "Bio"
        });

        var vUnused = await service.OlusturAsync(new VeterinerCreateViewModel
        {
            AdSoyad = "Dr. Yeni",
            Eposta = "yeni@koko.local",
            IlkSifre = "sau",
            Unvan = "Hekim",
            Biyografi = "Bio"
        });

        db.Randevular.Add(new Randevu
        {
            EvcilHayvanId = pet.Id,
            HizmetId = hizmet.Id,
            VeterinerId = vWithAppt.Deger,
            Baslangic = DateTime.Today.AddDays(1).AddHours(10),
            Bitis = DateTime.Today.AddDays(1).AddHours(10).AddMinutes(20),
            SureDakika = 20,
            Ucret = 500m
        });
        await db.SaveChangesAsync();

        // Has appointment -> deactivated
        var soft = await service.SilVeyaPasifYapAsync(vWithAppt.Deger);
        Assert.True(soft.BasariliMi);
        Assert.False(soft.Deger);
        Assert.False((await db.Veterinerler.AsNoTracking().SingleAsync(v => v.Id == vWithAppt.Deger)).AktifMi);

        // No history -> hard-deleted along with ApplicationUser
        var hard = await service.SilVeyaPasifYapAsync(vUnused.Deger);
        Assert.True(hard.BasariliMi);
        Assert.True(hard.Deger);
        Assert.False(await db.Veterinerler.AnyAsync(v => v.Id == vUnused.Deger));
        Assert.Null(await userManager.FindByEmailAsync("yeni@koko.local"));
    }

    private sealed class NoOpFileUploadService : IFileUploadService
    {
        public Task<Result<string>> UploadImageAsync(IFormFile? file, string folder, string? oldRelativePath = null)
            => Task.FromResult(Result<string>.Basari("/uploads/test.png"));
        public void Delete(string? relativePath) { }
    }
}
