using Koko.Web.ViewModels;

namespace Koko.Web.Services;

// Read-only service for public pages and shared layout data.
public interface IKlinikOkumaService
{
    Task<LayoutBilgiViewModel> GetLayoutBilgiAsync();
}
