using Koko.Web.ViewModels;

namespace Koko.Web.Services;

// Read-only service for public pages and shared layout data.
public interface IKlinikOkumaService
{
    Task<LayoutBilgiViewModel> GetLayoutBilgiAsync();
    Task<HomeViewModel> GetHomeAsync();
    Task<HakkimizdaViewModel> GetHakkimizdaAsync();
    Task<HizmetListeViewModel> GetHizmetlerAsync(string? arama = null);
    Task<HizmetDetayViewModel?> GetHizmetDetayAsync(int id);
    Task<List<VeterinerKartViewModel>> GetVeterinerlerAsync();
    Task<VeterinerDetayViewModel?> GetVeterinerDetayAsync(int id);
    Task<List<GaleriFotoViewModel>> GetGaleriAsync();
    Task<List<BlogKartViewModel>> GetBlogYazilariAsync();
    Task<BlogDetayViewModel?> GetBlogDetayAsync(int id);
    Task<List<SssSatirViewModel>> GetSssAsync();
}
