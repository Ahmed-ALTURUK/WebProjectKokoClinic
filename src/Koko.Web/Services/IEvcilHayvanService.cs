using Koko.Web.Models;
using Koko.Web.ViewModels;

namespace Koko.Web.Services;

public interface IEvcilHayvanService
{
    Task<List<EvcilHayvanKartViewModel>> ListeleBenimAsync();
    Task<EvcilHayvanDetayViewModel?> GetDetayAsync(int id);
    Task<EvcilHayvanKartViewModel?> GetKartAsync(int id);
    Task<EvcilHayvanFormViewModel?> GetFormAsync(int id);
    Task<Result<int>> OlusturAsync(EvcilHayvanFormViewModel form);
    Task<Result> GuncelleAsync(int id, EvcilHayvanFormViewModel form);
    Task<Result> SilAsync(int id);
}
