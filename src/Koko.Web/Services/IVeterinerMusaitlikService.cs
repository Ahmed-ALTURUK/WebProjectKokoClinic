using Koko.Web.Models;
using Koko.Web.ViewModels.Admin;

namespace Koko.Web.Services;

public interface IVeterinerMusaitlikService
{
    Task<PagedResult<MusaitlikListeItemViewModel>> ListeleAsync(int? veterinerId, int sayfa, int sayfaBoyutu = 15);
    Task<List<SecimItemViewModel>> GetVeterinerSecenekleriAsync();
    Task<MusaitlikListeItemViewModel?> GetDetayAsync(int id);
    Task<MusaitlikFormViewModel> GetCreateFormAsync(int? veterinerId = null);
    Task<MusaitlikFormViewModel?> GetEditFormAsync(int id);
    Task PopulateVeterinerlerAsync(MusaitlikFormViewModel form);
    Task<Result<int>> OlusturAsync(MusaitlikFormViewModel form);
    Task<Result> GuncelleAsync(int id, MusaitlikFormViewModel form);
    Task<Result> SilAsync(int id);
}
