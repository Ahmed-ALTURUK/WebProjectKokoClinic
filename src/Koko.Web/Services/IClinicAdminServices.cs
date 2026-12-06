using Koko.Web.Models;
using Koko.Web.ViewModels.Admin;

namespace Koko.Web.Services;

public interface IHizmetYonetimService
{
    Task<PagedResult<HizmetListeItemViewModel>> ListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10);
    Task<HizmetDetayAdminViewModel?> GetDetayAsync(int id);
    Task<HizmetFormViewModel?> GetFormAsync(int id);
    Task<Result<int>> OlusturAsync(HizmetFormViewModel form);
    Task<Result> GuncelleAsync(int id, HizmetFormViewModel form);
    // Returns true if hard-deleted, false if deactivated (Rule 9: Hizmet with appointments).
    Task<Result<bool>> SilVeyaPasifYapAsync(int id);
}

public interface IUzmanlikYonetimService
{
    Task<PagedResult<UzmanlikListeItemViewModel>> ListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10);
    Task<UzmanlikDetayAdminViewModel?> GetDetayAsync(int id);
    Task<UzmanlikFormViewModel?> GetFormAsync(int id);
    Task<Result<int>> OlusturAsync(UzmanlikFormViewModel form);
    Task<Result> GuncelleAsync(int id, UzmanlikFormViewModel form);
    Task<Result> SilAsync(int id);
}

public interface IKlinikAyarService
{
    Task<List<CalismaSaatiEditItemViewModel>> GetCalismaSaatleriAsync();
    Task<Result> GuncelleCalismaSaatleriAsync(List<CalismaSaatiEditItemViewModel> saatler);
    Task<KlinikBilgiFormViewModel> GetKlinikBilgiAsync();
    Task<Result> GuncelleKlinikBilgiAsync(KlinikBilgiFormViewModel form);
}
