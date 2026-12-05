using Koko.Web.Models;
using Koko.Web.ViewModels;

namespace Koko.Web.Services;

public interface IIletisimService
{
    Task<Result> GonderAsync(IletisimFormViewModel form);
}
