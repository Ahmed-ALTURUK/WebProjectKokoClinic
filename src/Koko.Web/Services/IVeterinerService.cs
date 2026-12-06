using Koko.Web.Models;
using Koko.Web.ViewModels.Admin;

namespace Koko.Web.Services;

public interface IVeterinerService
{
    Task<PagedResult<VeterinerListeItemViewModel>> ListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10);
    Task<VeterinerDetayAdminViewModel?> GetDetayAsync(int id);
    Task<VeterinerCreateViewModel> GetCreateFormAsync();
    Task<VeterinerEditViewModel?> GetEditFormAsync(int id);
    Task PopulateSeceneklerAsync(VeterinerCreateViewModel form);
    Task PopulateSeceneklerAsync(VeterinerEditViewModel form);
    Task<Result<int>> OlusturAsync(VeterinerCreateViewModel form);
    Task<Result> GuncelleAsync(int id, VeterinerEditViewModel form);
    // Returns true if hard-deleted, false if deactivated (Rule 9: Veteriner with history).
    Task<Result<bool>> SilVeyaPasifYapAsync(int id);
}
