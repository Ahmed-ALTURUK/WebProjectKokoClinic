using System.Text;
using Koko.Web.Data;
using Koko.Web.Models.Entities;
using Koko.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Koko.Tests;

public class PasswordResetTests
{
    [Fact]
    public async Task SmtpEpostaGonderici_HostBosIse_HataFirlatmadanLoglar()
    {
        var sender = new SmtpEpostaGonderici(
            Options.Create(new SmtpAyarlari { Host = "" }),
            NullLogger<SmtpEpostaGonderici>.Instance);

        Assert.False(sender.SmtpYapilandirildiMi);

        var ex = await Record.ExceptionAsync(() =>
            sender.GonderAsync("uye@kokoveteriner.local", "Test", "<p>Link</p>"));

        Assert.Null(ex);
    }

    [Fact]
    public void SmtpEpostaGonderici_HostDoluysa_YapilandirildiDoner()
    {
        var sender = new SmtpEpostaGonderici(
            Options.Create(new SmtpAyarlari { Host = "smtp.gmail.com", Port = 587 }),
            NullLogger<SmtpEpostaGonderici>.Instance);

        Assert.True(sender.SmtpYapilandirildiMi);
    }

    [Fact]
    public async Task IdentitySifreSifirlama_GecerliTokenIleGunceller_GecersizTokenReddeder()
    {
        await using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(conn));
        services.AddDataProtection();
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 3;
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser
        {
            UserName = "reset.test@kokoveteriner.local",
            Email = "reset.test@kokoveteriner.local",
            AdSoyad = "Test Üye"
        };

        var createRes = await userManager.CreateAsync(user, "eski123");
        Assert.True(createRes.Succeeded);

        // 1) Invalid token must fail
        var badRes = await userManager.ResetPasswordAsync(user, "gecersiz-token", "yeni456");
        Assert.False(badRes.Succeeded);

        // 2) Valid Base64Url round-tripped token must succeed
        var rawToken = await userManager.GeneratePasswordResetTokenAsync(user);
        var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken));
        var decoded = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encoded));

        var okRes = await userManager.ResetPasswordAsync(user, decoded, "yeni456");
        Assert.True(okRes.Succeeded);
        Assert.True(await userManager.CheckPasswordAsync(user, "yeni456"));
        Assert.False(await userManager.CheckPasswordAsync(user, "eski123"));
    }
}
