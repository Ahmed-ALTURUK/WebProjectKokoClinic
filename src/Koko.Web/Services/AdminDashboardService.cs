using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly AppDbContext _db;

    public AdminDashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AdminDashboardViewModel> GetOzetAsync()
    {
        var todayStart = DateTime.Today;
        var todayEnd = todayStart.AddDays(1);

        var uyeRoleId = await _db.Roles
            .AsNoTracking()
            .Where(r => r.Name == Roles.Uye)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var uyeSayisi = string.IsNullOrEmpty(uyeRoleId)
            ? 0
            : await _db.UserRoles.AsNoTracking().CountAsync(ur => ur.RoleId == uyeRoleId);

        return new AdminDashboardViewModel
        {
            BekleyenRandevuSayisi = await _db.Randevular
                .AsNoTracking()
                .CountAsync(r => r.Durum == RandevuDurumu.Bekliyor),
            BugunkuRandevuSayisi = await _db.Randevular
                .AsNoTracking()
                .CountAsync(r => r.Baslangic >= todayStart && r.Baslangic < todayEnd),
            UyeSayisi = uyeSayisi,
            EvcilHayvanSayisi = await _db.EvcilHayvanlar.AsNoTracking().CountAsync(),
            OkunmamisMesajSayisi = await _db.IletisimMesajlari.AsNoTracking().CountAsync(m => !m.OkunduMu)
        };
    }

    public async Task<PagedResult<UyeListeItemViewModel>> GetUyelerAsync(string? arama, int sayfa, int sayfaBoyutu = 15)
    {
        sayfa = Math.Max(1, sayfa);

        var uyeRoleId = await _db.Roles
            .AsNoTracking()
            .Where(r => r.Name == Roles.Uye)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        if (string.IsNullOrEmpty(uyeRoleId))
        {
            return new PagedResult<UyeListeItemViewModel> { Page = sayfa, PageSize = sayfaBoyutu, Search = arama?.Trim() };
        }

        var query = from u in _db.Users.AsNoTracking()
                    join ur in _db.UserRoles.AsNoTracking() on u.Id equals ur.UserId
                    where ur.RoleId == uyeRoleId
                    select u;

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(u => u.AdSoyad.Contains(term) || (u.Email != null && u.Email.Contains(term)));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(u => u.AdSoyad)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(u => new UyeListeItemViewModel
            {
                AdSoyad = u.AdSoyad,
                Eposta = u.Email ?? string.Empty,
                Telefon = u.Telefon,
                EvcilHayvanSayisi = u.EvcilHayvanlar.Count
            })
            .ToListAsync();

        return new PagedResult<UyeListeItemViewModel>
        {
            Items = items,
            Page = sayfa,
            PageSize = sayfaBoyutu,
            TotalCount = total,
            Search = arama?.Trim()
        };
    }
}
