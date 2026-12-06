using Koko.Web.Models;
using Koko.Web.ViewModels;

namespace Koko.Web.Services;

// Examination notes (MuayeneNotu):
// - Created/edited ONLY by the appointment's veterinarian and ONLY for Tamamlandi appointments.
// - Admin can view and delete.
// - Pet owner can view (read-only).
public interface IMuayeneNotuService
{
    Task<Result<MuayeneNotuFormViewModel>> GetFormForRandevuAsync(int randevuId);
    Task<Result<int>> KaydetAsync(MuayeneNotuFormViewModel form);
    Task<MuayeneNotuDetayViewModel?> GetDetayByRandevuAsync(int randevuId);
    Task<Result> SilAsync(int randevuId);
}
