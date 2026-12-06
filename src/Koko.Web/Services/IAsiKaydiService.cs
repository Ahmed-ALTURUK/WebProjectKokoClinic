using Koko.Web.Models;
using Koko.Web.ViewModels;
using Koko.Web.ViewModels.Admin;

namespace Koko.Web.Services;

public interface IAsiKaydiService
{
    Task<PagedResult<AsiKaydiListeItemViewModel>> ListeleYonetimAsync(int? hayvanId, string? arama, int sayfa, int sayfaBoyutu = 15);
    Task<AsiKaydiListeItemViewModel?> GetYonetimDetayAsync(int id);
    Task<AsiKaydiFormViewModel> GetCreateFormAsync(int? hayvanId = null);
    Task<AsiKaydiFormViewModel?> GetEditFormAsync(int id);
    Task PopulateSeceneklerAsync(AsiKaydiFormViewModel form);
    Task<Result<int>> OlusturAsync(AsiKaydiFormViewModel form);
    Task<Result> GuncelleAsync(int id, AsiKaydiFormViewModel form);
    Task<Result> SilAsync(int id);

    // Read-only list for owner / related vet / admin (reused by REST API & MCP).
    Task<List<AsiKaydiSatirViewModel>?> GetHayvanAsilariAsync(int evcilHayvanId);
}
