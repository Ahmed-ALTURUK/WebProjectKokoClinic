using Koko.Web.Dtos;

namespace Koko.Web.Services;

// Service layer for API LINQ queries and revenue reports.
public interface IRaporService
{
    Task<List<VeterinerApiDto>> ListeleVeterinerlerAsync(string? uzmanlik = null, int? hizmetId = null);
    Task<bool> HizmetAktifMiAsync(int hizmetId);
    Task<HizmetRaporuApiDto> GetHizmetRaporuAsync(DateOnly? baslangic = null, DateOnly? bitis = null);
}
