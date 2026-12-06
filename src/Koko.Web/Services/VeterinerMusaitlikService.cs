using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class VeterinerMusaitlikService : IVeterinerMusaitlikService
{
    private readonly AppDbContext _db;

    public VeterinerMusaitlikService(AppDbContext db) => _db = db;

    public async Task<PagedResult<MusaitlikListeItemViewModel>> ListeleAsync(int? veterinerId, int sayfa, int sayfaBoyutu = 15)
    {
        sayfa = Math.Max(1, sayfa);
        var query = _db.VeterinerMusaitlikler.AsNoTracking();

        if (veterinerId.HasValue)
        {
            query = query.Where(m => m.VeterinerId == veterinerId.Value);
        }

        var all = await query
            .Select(m => new MusaitlikListeItemViewModel
            {
                Id = m.Id,
                VeterinerId = m.VeterinerId,
                VeterinerAdSoyad = m.Veteriner!.AdSoyad,
                Gun = m.Gun,
                BaslangicSaati = m.BaslangicSaati,
                BitisSaati = m.BitisSaati
            })
            .ToListAsync();

        var ordered = all
            .OrderBy(m => m.VeterinerAdSoyad)
            .ThenBy(m => ((int)m.Gun + 6) % 7)
            .ThenBy(m => m.BaslangicSaati)
            .ToList();

        return new PagedResult<MusaitlikListeItemViewModel>
        {
            Items = ordered.Skip((sayfa - 1) * sayfaBoyutu).Take(sayfaBoyutu).ToList(),
            Page = sayfa,
            PageSize = sayfaBoyutu,
            TotalCount = ordered.Count
        };
    }

    public Task<List<SecimItemViewModel>> GetVeterinerSecenekleriAsync() =>
        _db.Veterinerler.AsNoTracking()
            .OrderBy(v => v.AdSoyad)
            .Select(v => new SecimItemViewModel { Id = v.Id, Ad = v.AdSoyad })
            .ToListAsync();

    public async Task<MusaitlikListeItemViewModel?> GetDetayAsync(int id)
    {
        return await _db.VeterinerMusaitlikler
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MusaitlikListeItemViewModel
            {
                Id = m.Id,
                VeterinerId = m.VeterinerId,
                VeterinerAdSoyad = m.Veteriner!.AdSoyad,
                Gun = m.Gun,
                BaslangicSaati = m.BaslangicSaati,
                BitisSaati = m.BitisSaati
            })
            .FirstOrDefaultAsync();
    }

    public async Task<MusaitlikFormViewModel> GetCreateFormAsync(int? veterinerId = null)
    {
        var form = new MusaitlikFormViewModel();
        if (veterinerId.HasValue) form.VeterinerId = veterinerId.Value;
        await PopulateVeterinerlerAsync(form);
        return form;
    }

    public async Task<MusaitlikFormViewModel?> GetEditFormAsync(int id)
    {
        var form = await _db.VeterinerMusaitlikler
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MusaitlikFormViewModel
            {
                Id = m.Id,
                VeterinerId = m.VeterinerId,
                Gun = m.Gun,
                BaslangicSaati = m.BaslangicSaati,
                BitisSaati = m.BitisSaati
            })
            .FirstOrDefaultAsync();

        if (form != null)
        {
            await PopulateVeterinerlerAsync(form);
        }

        return form;
    }

    public async Task PopulateVeterinerlerAsync(MusaitlikFormViewModel form)
    {
        form.Veterinerler = await GetVeterinerSecenekleriAsync();
    }

    public async Task<Result<int>> OlusturAsync(MusaitlikFormViewModel form)
    {
        var validationError = await ValidateWindowAsync(form, excludeId: null);
        if (validationError != null)
        {
            return Result<int>.Basarisiz(validationError.Value);
        }

        var entity = new VeterinerMusaitlik
        {
            VeterinerId = form.VeterinerId,
            Gun = form.Gun,
            BaslangicSaati = form.BaslangicSaati,
            BitisSaati = form.BitisSaati
        };

        _db.VeterinerMusaitlikler.Add(entity);
        await _db.SaveChangesAsync();
        return Result<int>.Basari(entity.Id);
    }

    public async Task<Result> GuncelleAsync(int id, MusaitlikFormViewModel form)
    {
        var entity = await _db.VeterinerMusaitlikler.FindAsync(id);
        if (entity == null)
        {
            return Result.Basarisiz(YonetimHata.Bulunamadi);
        }

        var validationError = await ValidateWindowAsync(form, excludeId: id);
        if (validationError != null)
        {
            return Result.Basarisiz(validationError.Value);
        }

        entity.VeterinerId = form.VeterinerId;
        entity.Gun = form.Gun;
        entity.BaslangicSaati = form.BaslangicSaati;
        entity.BitisSaati = form.BitisSaati;

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> SilAsync(int id)
    {
        var entity = await _db.VeterinerMusaitlikler.FindAsync(id);
        if (entity == null)
        {
            return Result.Basarisiz(YonetimHata.Bulunamadi);
        }

        _db.VeterinerMusaitlikler.Remove(entity);
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    private async Task<YonetimHata?> ValidateWindowAsync(MusaitlikFormViewModel form, int? excludeId)
    {
        // Rule 1: Start time must be strictly earlier than end time.
        if (form.BaslangicSaati >= form.BitisSaati)
        {
            return YonetimHata.GecersizSaatAraligi;
        }

        if (!await _db.Veterinerler.AnyAsync(v => v.Id == form.VeterinerId))
        {
            return YonetimHata.Bulunamadi;
        }

        // Rule 2: No overlapping windows for the same vet on the same weekday.
        // Overlap formula: a.Start < b.End && b.Start < a.End (back-to-back windows are allowed).
        var existingSameDay = await _db.VeterinerMusaitlikler
            .AsNoTracking()
            .Where(m => m.VeterinerId == form.VeterinerId && m.Gun == form.Gun && (!excludeId.HasValue || m.Id != excludeId.Value))
            .Select(m => new { m.BaslangicSaati, m.BitisSaati })
            .ToListAsync();

        var hasOverlap = existingSameDay.Any(m =>
            form.BaslangicSaati < m.BitisSaati && m.BaslangicSaati < form.BitisSaati);

        return hasOverlap ? YonetimHata.MusaitlikCakisma : null;
    }
}
