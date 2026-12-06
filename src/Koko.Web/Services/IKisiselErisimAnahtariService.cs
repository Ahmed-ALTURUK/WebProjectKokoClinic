using Koko.Web.Models;
using Koko.Web.ViewModels;

namespace Koko.Web.Services;

public interface IKisiselErisimAnahtariService
{
    Task<List<ErisimAnahtariItemViewModel>> ListeleBenimAnahtarlarimAsync();
    Task<Result<YeniErisimAnahtariViewModel>> OlusturAsync(string ad);
    Task<Result> IptalEtAsync(int id);
    Task<string?> DogrulaVeKullanAsync(string plainToken);
}
