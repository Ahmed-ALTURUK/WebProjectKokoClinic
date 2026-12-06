using System.Security.Claims;
using Koko.Web.Data;
using Koko.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

// Scoped per HTTP request: reads claims from HttpContext and caches VeterinerId after the first lookup.
public class HttpContextCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AppDbContext _db;

    private bool _veterinerIdLoaded;
    private int? _veterinerId;

    public HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor, AppDbContext db)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public string? UserId => Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true && !string.IsNullOrEmpty(UserId);
    public bool IsAdmin => Principal?.IsInRole(Roles.Admin) == true;
    public bool IsVeteriner => Principal?.IsInRole(Roles.Veteriner) == true;
    public bool IsUye => Principal?.IsInRole(Roles.Uye) == true;

    public async Task<int?> GetVeterinerIdAsync()
    {
        if (_veterinerIdLoaded)
        {
            return _veterinerId;
        }

        _veterinerIdLoaded = true;

        if (!IsAuthenticated || !IsVeteriner || string.IsNullOrEmpty(UserId))
        {
            _veterinerId = null;
            return null;
        }

        _veterinerId = await _db.Veterinerler
            .AsNoTracking()
            .Where(v => v.KullaniciId == UserId)
            .Select(v => (int?)v.Id)
            .FirstOrDefaultAsync();

        return _veterinerId;
    }
}
