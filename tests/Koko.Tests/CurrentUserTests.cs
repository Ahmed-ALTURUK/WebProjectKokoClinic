using System.Security.Claims;
using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Koko.Tests;

public class CurrentUserTests
{
    [Fact]
    public async Task HttpContextCurrentUser_ReadsClaims_AndCachesVeterinerIdPerRequest()
    {
        await using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var vetUser = new ApplicationUser { Id = "vet-user-1", UserName = "v@t.local", Email = "v@t.local", AdSoyad = "Dr. Vet" };
        db.Users.Add(vetUser);
        var vet = new Veteriner { AdSoyad = "Dr. Vet", Unvan = "Hekim", Biyografi = "Bio", KullaniciId = vetUser.Id, AktifMi = true };
        db.Veterinerler.Add(vet);
        await db.SaveChangesAsync();

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, vetUser.Id),
                new Claim(ClaimTypes.Role, Roles.Veteriner)
            }, "TestAuth"))
        };

        var accessor = new HttpContextAccessor { HttpContext = httpContext };
        var currentUser = new HttpContextCurrentUser(accessor, db);

        Assert.True(currentUser.IsAuthenticated);
        Assert.Equal(vetUser.Id, currentUser.UserId);
        Assert.True(currentUser.IsVeteriner);
        Assert.False(currentUser.IsAdmin);
        Assert.False(currentUser.IsUye);

        var firstLookup = await currentUser.GetVeterinerIdAsync();
        Assert.Equal(vet.Id, firstLookup);

        // Remove row from DB to prove the second call returns the cached value without re-querying.
        db.Veterinerler.Remove(vet);
        await db.SaveChangesAsync();

        var cachedLookup = await currentUser.GetVeterinerIdAsync();
        Assert.Equal(vet.Id, cachedLookup);
    }

    [Fact]
    public async Task HttpContextCurrentUser_ForNonVet_ReturnsNullVeterinerId()
    {
        await using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "member-1"),
                new Claim(ClaimTypes.Role, Roles.Uye)
            }, "TestAuth"))
        };

        var currentUser = new HttpContextCurrentUser(new HttpContextAccessor { HttpContext = httpContext }, db);
        Assert.True(currentUser.IsUye);
        Assert.Null(await currentUser.GetVeterinerIdAsync());
    }
}
