using Koko.Web.Data;
using Koko.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class KlinikOkumaService : IKlinikOkumaService
{
    private readonly AppDbContext _db;

    public KlinikOkumaService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<LayoutBilgiViewModel> GetLayoutBilgiAsync()
    {
        var bilgi = await _db.KlinikBilgiler
            .AsNoTracking()
            .Select(k => new LayoutBilgiViewModel
            {
                Ad = k.Ad,
                Adres = k.Adres,
                Telefon = k.Telefon,
                AcilTelefon = k.AcilTelefon,
                Eposta = k.Eposta
            })
            .FirstOrDefaultAsync() ?? new LayoutBilgiViewModel();

        bilgi.Hizmetler = await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.AktifMi)
            .OrderBy(h => h.Id)
            .Take(5)
            .Select(h => new HizmetKisaViewModel
            {
                Id = h.Id,
                Ad = h.Ad
            })
            .ToListAsync();

        return bilgi;
    }
}
