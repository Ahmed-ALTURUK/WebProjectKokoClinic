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
}
