using Koko.Web.Models;
using Koko.Web.ViewModels.Admin;

namespace Koko.Web.Services;

public interface IIcerikYonetimService
{
    // Blog
    Task<PagedResult<BlogFormViewModel>> BlogListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10);
    Task<BlogFormViewModel?> BlogGetirAsync(int id);
    Task<Result<int>> BlogOlusturAsync(BlogFormViewModel form);
    Task<Result> BlogGuncelleAsync(int id, BlogFormViewModel form);
    Task<Result> BlogSilAsync(int id);

    // SSS
    Task<PagedResult<SssFormViewModel>> SssListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10);
    Task<SssFormViewModel?> SssGetirAsync(int id);
    Task<Result<int>> SssOlusturAsync(SssFormViewModel form);
    Task<Result> SssGuncelleAsync(int id, SssFormViewModel form);
    Task<Result> SssSilAsync(int id);

    // Musteri Yorumlari
    Task<PagedResult<MusteriYorumuFormViewModel>> YorumListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 10);
    Task<MusteriYorumuFormViewModel?> YorumGetirAsync(int id);
    Task<Result<int>> YorumOlusturAsync(MusteriYorumuFormViewModel form);
    Task<Result> YorumGuncelleAsync(int id, MusteriYorumuFormViewModel form);
    Task<Result> YorumSilAsync(int id);

    // Galeri
    Task<PagedResult<GaleriFotoFormViewModel>> GaleriListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 12);
    Task<GaleriFotoFormViewModel?> GaleriGetirAsync(int id);
    Task<Result<int>> GaleriOlusturAsync(GaleriFotoFormViewModel form);
    Task<Result> GaleriGuncelleAsync(int id, GaleriFotoFormViewModel form);
    Task<Result> GaleriSilAsync(int id);

    // Iletisim Mesajlari
    Task<PagedResult<IletisimMesajiListeItemViewModel>> MesajListeleAsync(string? arama, int sayfa, int sayfaBoyutu = 15);
    Task<IletisimMesajiDetayViewModel?> MesajGetirVeOkunduIsaretleAsync(int id);
    Task<IletisimMesajiDetayViewModel?> MesajGetirAsync(int id);
    Task<Result> MesajSilAsync(int id);
}
