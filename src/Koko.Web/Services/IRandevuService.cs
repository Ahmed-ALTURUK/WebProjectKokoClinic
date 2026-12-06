using Koko.Web.Dtos;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels;
using Koko.Web.ViewModels.Admin;

namespace Koko.Web.Services;

// Single source of truth for all appointment slot queries and booking rules.
public interface IRandevuService
{
    Task<List<UygunSaatlerHekimDto>> GetUygunSaatlerAsync(int hizmetId, DateOnly tarih, int? veterinerId = null, int? haricRandevuId = null);
    Task<List<UygunHekimDto>> GetUygunHekimlerAsync(int hizmetId, DateOnly tarih);

    Task<Result<int>> OlusturAsync(RandevuOlusturDto dto);
    Task<Result> GuncelleAsync(int id, RandevuOlusturDto dto);
    Task<Result> SilAsync(int id);

    // Approval / rejection / completion workflow (Admin any; Veteriner only own).
    Task<Result> OnaylaAsync(int id);
    Task<Result> ReddetAsync(int id, string redNedeni);
    Task<Result> TamamlaAsync(int id);

    Task<List<RandevuOzetDto>> ListeleBenimRandevularimAsync(RandevuDurumu? durum = null);
    Task<RandevuDetayDto?> GetBenimRandevuDetayAsync(int id);
    // Authorized read for API/MCP: returns appointment if caller is owner, appointment's vet, or Admin.
    Task<RandevuDetayDto?> GetRandevuDetayYetkiliAsync(int id);

    // Veteriner panel read methods (strictly scoped to the logged-in veterinarian).
    Task<VeterinerDashboardViewModel> GetVeterinerDashboardAsync();
    Task<List<YonetimRandevuSatirViewModel>> ListeleVeterinerRandevulariAsync(DateOnly? tarih, RandevuDurumu? durum);
    Task<HastaGecmisiViewModel?> GetHastaGecmisiAsync(int evcilHayvanId);

    // Admin full CRUD (reuses the exact same booking & conflict rules).
    Task<AdminRandevuListeViewModel> ListeleAdminRandevulariAsync(DateOnly? tarih, int? veterinerId, RandevuDurumu? durum, int sayfa = 1, int sayfaBoyutu = 15);
    Task<RandevuDetayDto?> GetAdminRandevuDetayAsync(int id);
    Task<AdminRandevuFormViewModel> GetAdminFormSeceneklerAsync(AdminRandevuFormViewModel? existing = null);
    Task<Result<int>> AdminOlusturAsync(RandevuOlusturDto dto);
    Task<Result> AdminGuncelleAsync(int id, RandevuOlusturDto dto);
    Task<Result> AdminSilAsync(int id);
}
