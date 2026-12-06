using Koko.Web.ViewModels.Admin;

namespace Koko.Web.Services;

public interface IAdminDashboardService
{
    Task<AdminDashboardViewModel> GetOzetAsync();
}
