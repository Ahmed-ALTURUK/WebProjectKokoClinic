using Koko.Web.Dtos;
using Koko.Web.Models;
using Koko.Web.Models.Enums;

namespace Koko.Web.Services;

// Single source of truth for all appointment slot queries and booking rules.
public interface IRandevuService
{
    Task<List<UygunSaatlerHekimDto>> GetUygunSaatlerAsync(int hizmetId, DateOnly tarih, int? veterinerId = null, int? haricRandevuId = null);
    Task<List<UygunHekimDto>> GetUygunHekimlerAsync(int hizmetId, DateOnly tarih);

    Task<Result<int>> OlusturAsync(RandevuOlusturDto dto);
    Task<Result> GuncelleAsync(int id, RandevuOlusturDto dto);
    Task<Result> SilAsync(int id);

    Task<List<RandevuOzetDto>> ListeleBenimRandevularimAsync(RandevuDurumu? durum = null);
    Task<RandevuDetayDto?> GetBenimRandevuDetayAsync(int id);
}
