using Koko.Web.ViewModels.Admin;

namespace Koko.Web.Services;

public interface IAdminDashboardService
{
    Task<AdminDashboardViewModel> GetOzetAsync();
    Task<PagedResult<UyeListeItemViewModel>> GetUyelerAsync(string? arama, int sayfa, int sayfaBoyutu = 15);
}
