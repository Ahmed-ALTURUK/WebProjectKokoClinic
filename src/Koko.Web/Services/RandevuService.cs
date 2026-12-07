using System.Collections.Concurrent;
using Koko.Web.Data;
using Koko.Web.Dtos;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels;
using Koko.Web.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class RandevuService : IRandevuService
{
    private const int SlotAdimDakika = 15;

    // Per-vet semaphore prevents two concurrent bookings for the same vet from both passing the overlap check.
    private static readonly ConcurrentDictionary<int, SemaphoreSlim> VetLocks = new();

    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _timeProvider;

    public RandevuService(AppDbContext db, ICurrentUser currentUser, TimeProvider? timeProvider = null)
    {
        _db = db;
        _currentUser = currentUser;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    private DateTime SimdiLocal() => _timeProvider.GetLocalNow().DateTime;

    // Two half-open intervals [aStart, aEnd) and [bStart, bEnd) overlap iff aStart < bEnd && bStart < aEnd.
    // Back-to-back appointments (aEnd == bStart) do NOT overlap and are allowed.
    internal static bool CakisirMi(DateTime aBaslangic, DateTime aBitis, DateTime bBaslangic, DateTime bBitis)
        => aBaslangic < bBitis && bBaslangic < aBitis;

    private static SemaphoreSlim GetVetLock(int veterinerId)
        => VetLocks.GetOrAdd(veterinerId, _ => new SemaphoreSlim(1, 1));

    public async Task<List<UygunSaatlerHekimDto>> GetUygunSaatlerAsync(int hizmetId, DateOnly tarih, int? veterinerId = null, int? haricRandevuId = null)
    {
        var now = SimdiLocal();

        // Entire requested date is already in the past.
        if (tarih < DateOnly.FromDateTime(now))
        {
            return new List<UygunSaatlerHekimDto>();
        }

        var hizmet = await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.Id == hizmetId && h.AktifMi)
            .Select(h => new { h.Id, h.SureDakika })
            .FirstOrDefaultAsync();

        if (hizmet == null)
        {
            return new List<UygunSaatlerHekimDto>();
        }

        var gun = tarih.DayOfWeek;
        var klinikSaat = await _db.KlinikCalismaSaatleri
            .AsNoTracking()
            .Where(k => k.Gun == gun)
            .Select(k => new { k.AcilisSaati, k.KapanisSaati, k.KapaliMi })
            .FirstOrDefaultAsync();

        if (klinikSaat == null || klinikSaat.KapaliMi || klinikSaat.AcilisSaati >= klinikSaat.KapanisSaati)
        {
            return new List<UygunSaatlerHekimDto>();
        }

        // Active vets who offer this service (optionally filtered to a single vet).
        var vetQuery = _db.Veterinerler
            .AsNoTracking()
            .Where(v => v.AktifMi && v.Hizmetler.Any(h => h.Id == hizmetId));

        if (veterinerId.HasValue)
        {
            vetQuery = vetQuery.Where(v => v.Id == veterinerId.Value);
        }

        var vets = await vetQuery
            .OrderBy(v => v.AdSoyad)
            .Select(v => new
            {
                v.Id,
                v.AdSoyad,
                v.Unvan,
                v.FotografYolu,
                Musaitlikler = v.Musaitlikler
                    .Where(m => m.Gun == gun && m.BaslangicSaati < m.BitisSaati)
                    .OrderBy(m => m.BaslangicSaati)
                    .Select(m => new { m.BaslangicSaati, m.BitisSaati })
                    .ToList()
            })
            .ToListAsync();

        if (vets.Count == 0)
        {
            return new List<UygunSaatlerHekimDto>();
        }

        var vetIds = vets.Select(v => v.Id).ToList();
        var gunBaslangic = tarih.ToDateTime(TimeOnly.MinValue);
        var gunBitis = gunBaslangic.AddDays(1);

        // Only Bekliyor and Onaylandi appointments block slots; Reddedildi does not block.
        // Non-admin callers can only exclude their own appointment via haricRandevuId.
        var callerUserId = _currentUser.UserId;
        var isAdmin = _currentUser.IsAdmin;
        var aktifRandevular = await _db.Randevular
            .AsNoTracking()
            .Where(r => vetIds.Contains(r.VeterinerId)
                && (!haricRandevuId.HasValue || r.Id != haricRandevuId.Value || (!isAdmin && r.EvcilHayvan!.SahipId != callerUserId))
                && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                && r.Baslangic < gunBitis
                && r.Bitis > gunBaslangic)
            .Select(r => new { r.VeterinerId, r.Baslangic, r.Bitis })
            .ToListAsync();

        var randevuByVet = aktifRandevular
            .GroupBy(r => r.VeterinerId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var result = new List<UygunSaatlerHekimDto>();

        foreach (var vet in vets)
        {
            var saatler = new SortedSet<TimeOnly>();
            randevuByVet.TryGetValue(vet.Id, out var vetRandevular);

            foreach (var w in vet.Musaitlikler)
            {
                // Intersect clinic working hours with the veterinarian's availability window.
                var pencereBaslangic = klinikSaat.AcilisSaati > w.BaslangicSaati ? klinikSaat.AcilisSaati : w.BaslangicSaati;
                var pencereBitis = klinikSaat.KapanisSaati < w.BitisSaati ? klinikSaat.KapanisSaati : w.BitisSaati;

                if (pencereBaslangic >= pencereBitis)
                {
                    continue;
                }

                var slotBaslangic = tarih.ToDateTime(pencereBaslangic);
                var pencereBitisDt = tarih.ToDateTime(pencereBitis);

                while (slotBaslangic.AddMinutes(hizmet.SureDakika) <= pencereBitisDt)
                {
                    var slotBitis = slotBaslangic.AddMinutes(hizmet.SureDakika);

                    if (slotBaslangic > now)
                    {
                        var cakismaVar = vetRandevular != null &&
                            vetRandevular.Any(r => CakisirMi(slotBaslangic, slotBitis, r.Baslangic, r.Bitis));

                        if (!cakismaVar)
                        {
                            saatler.Add(TimeOnly.FromDateTime(slotBaslangic));
                        }
                    }

                    slotBaslangic = slotBaslangic.AddMinutes(SlotAdimDakika);
                }
            }

            if (saatler.Count > 0)
            {
                result.Add(new UygunSaatlerHekimDto
                {
                    VeterinerId = vet.Id,
                    AdSoyad = vet.AdSoyad,
                    Unvan = vet.Unvan,
                    FotografYolu = vet.FotografYolu,
                    Saatler = saatler.ToList()
                });
            }
        }

        return result;
    }

    public async Task<List<UygunHekimDto>> GetUygunHekimlerAsync(int hizmetId, DateOnly tarih)
    {
        var hekimSaatler = await GetUygunSaatlerAsync(hizmetId, tarih);

        return hekimSaatler
            .Select(h => new UygunHekimDto
            {
                VeterinerId = h.VeterinerId,
                AdSoyad = h.AdSoyad,
                Unvan = h.Unvan,
                FotografYolu = h.FotografYolu,
                MusaitSlotSayisi = h.Saatler.Count
            })
            .ToList();
    }

    public async Task<Result<int>> OlusturAsync(RandevuOlusturDto dto)
    {
        if (!_currentUser.IsAuthenticated || string.IsNullOrEmpty(_currentUser.UserId))
        {
            return Result<int>.Basarisiz(RandevuHata.Yetkisiz);
        }

        var vetLock = GetVetLock(dto.VeterinerId);
        await vetLock.WaitAsync();
        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            var validasyon = await DogrulaBookingAsync(dto, _currentUser.UserId, haricRandevuId: null);
            if (!validasyon.BasariliMi)
            {
                return Result<int>.Basarisiz(validasyon.Hata!);
            }

            var info = validasyon.Deger!;
            var now = SimdiLocal();

            var randevu = new Randevu
            {
                EvcilHayvanId = dto.EvcilHayvanId,
                HizmetId = dto.HizmetId,
                VeterinerId = dto.VeterinerId,
                Baslangic = dto.Baslangic,
                Bitis = info.Bitis,
                SureDakika = info.SureDakika,
                Ucret = info.Ucret,
                Durum = RandevuDurumu.Bekliyor,
                SahipNotu = string.IsNullOrWhiteSpace(dto.SahipNotu) ? null : dto.SahipNotu.Trim(),
                OlusturmaTarihi = now,
                GuncellemeTarihi = now
            };

            _db.Randevular.Add(randevu);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Result<int>.Basari(randevu.Id);
        }
        finally
        {
            vetLock.Release();
        }
    }

    public async Task<Result> GuncelleAsync(int id, RandevuOlusturDto dto)
    {
        if (!_currentUser.IsAuthenticated || string.IsNullOrEmpty(_currentUser.UserId))
        {
            return Result.Basarisiz(RandevuHata.Yetkisiz);
        }

        var existingVetId = await _db.Randevular
            .AsNoTracking()
            .Where(r => r.Id == id && r.EvcilHayvan!.SahipId == _currentUser.UserId)
            .Select(r => (int?)r.VeterinerId)
            .FirstOrDefaultAsync();

        if (!existingVetId.HasValue)
        {
            return Result.Basarisiz(RandevuHata.Bulunamadi);
        }

        // Lock vet(s) in ascending ID order to avoid deadlocks when moving an appointment to another vet.
        var vetIdsToLock = existingVetId.Value == dto.VeterinerId
            ? new[] { dto.VeterinerId }
            : new[] { existingVetId.Value, dto.VeterinerId }.OrderBy(x => x).ToArray();

        var locks = vetIdsToLock.Select(GetVetLock).ToArray();
        foreach (var l in locks)
        {
            await l.WaitAsync();
        }

        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            var randevu = await _db.Randevular
                .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan!.SahipId == _currentUser.UserId);

            if (randevu == null)
            {
                return Result.Basarisiz(RandevuHata.Bulunamadi);
            }

            if (randevu.Durum != RandevuDurumu.Bekliyor)
            {
                return Result.Basarisiz(RandevuHata.SadeceBekliyorDuzenlenebilir);
            }

            var validasyon = await DogrulaBookingAsync(dto, _currentUser.UserId, haricRandevuId: id);
            if (!validasyon.BasariliMi)
            {
                return Result.Basarisiz(validasyon.Hata!);
            }

            var info = validasyon.Deger!;
            randevu.EvcilHayvanId = dto.EvcilHayvanId;
            randevu.HizmetId = dto.HizmetId;
            randevu.VeterinerId = dto.VeterinerId;
            randevu.Baslangic = dto.Baslangic;
            randevu.Bitis = info.Bitis;
            randevu.SureDakika = info.SureDakika;
            randevu.Ucret = info.Ucret;
            randevu.SahipNotu = string.IsNullOrWhiteSpace(dto.SahipNotu) ? null : dto.SahipNotu.Trim();
            randevu.GuncellemeTarihi = SimdiLocal();

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Result.Basari();
        }
        finally
        {
            for (var i = locks.Length - 1; i >= 0; i--)
            {
                locks[i].Release();
            }
        }
    }

    public async Task<Result> SilAsync(int id)
    {
        if (!_currentUser.IsAuthenticated || string.IsNullOrEmpty(_currentUser.UserId))
        {
            return Result.Basarisiz(RandevuHata.Yetkisiz);
        }

        var randevu = await _db.Randevular
            .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan!.SahipId == _currentUser.UserId);

        if (randevu == null)
        {
            return Result.Basarisiz(RandevuHata.Bulunamadi);
        }

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            return Result.Basarisiz(RandevuHata.SadeceBekliyorDuzenlenebilir);
        }

        _db.Randevular.Remove(randevu);
        await _db.SaveChangesAsync();

        return Result.Basari();
    }

    public async Task<Result> OnaylaAsync(int id)
    {
        var yetki = await GetYonetimKapsamAsync();
        if (!yetki.BasariliMi)
        {
            return Result.Basarisiz(yetki.Hata!);
        }

        var vetIdOpt = await _db.Randevular
            .AsNoTracking()
            .Where(r => r.Id == id && (!yetki.Deger.HasValue || r.VeterinerId == yetki.Deger.Value))
            .Select(r => (int?)r.VeterinerId)
            .FirstOrDefaultAsync();

        if (!vetIdOpt.HasValue)
        {
            return Result.Basarisiz(RandevuHata.Bulunamadi);
        }

        var vetLock = GetVetLock(vetIdOpt.Value);
        await vetLock.WaitAsync();
        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            var randevu = await _db.Randevular
                .FirstOrDefaultAsync(r => r.Id == id && (!yetki.Deger.HasValue || r.VeterinerId == yetki.Deger.Value));

            if (randevu == null)
            {
                return Result.Basarisiz(RandevuHata.Bulunamadi);
            }

            if (randevu.Durum != RandevuDurumu.Bekliyor)
            {
                return Result.Basarisiz(RandevuHata.GecersizDurumGecisi);
            }

            // Re-check conflicts against other active (Bekliyor/Onaylandi) appointments for vet and pet.
            var hekimCakisma = await _db.Randevular
                .AsNoTracking()
                .AnyAsync(r => r.Id != id
                    && r.VeterinerId == randevu.VeterinerId
                    && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                    && r.Baslangic < randevu.Bitis
                    && randevu.Baslangic < r.Bitis);

            if (hekimCakisma)
            {
                return Result.Basarisiz(RandevuHata.HekimCakisma);
            }

            var hayvanCakisma = await _db.Randevular
                .AsNoTracking()
                .AnyAsync(r => r.Id != id
                    && r.EvcilHayvanId == randevu.EvcilHayvanId
                    && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                    && r.Baslangic < randevu.Bitis
                    && randevu.Baslangic < r.Bitis);

            if (hayvanCakisma)
            {
                return Result.Basarisiz(RandevuHata.HayvanCakisma);
            }

            randevu.Durum = RandevuDurumu.Onaylandi;
            randevu.RedNedeni = null;
            randevu.GuncellemeTarihi = SimdiLocal();

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Result.Basari();
        }
        finally
        {
            vetLock.Release();
        }
    }

    public async Task<Result> ReddetAsync(int id, string redNedeni)
    {
        var yetki = await GetYonetimKapsamAsync();
        if (!yetki.BasariliMi)
        {
            return Result.Basarisiz(yetki.Hata!);
        }

        var trimmed = redNedeni?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(trimmed) || trimmed.Length > 500)
        {
            return Result.Basarisiz(RandevuHata.RedNedeniZorunlu);
        }

        var randevu = await _db.Randevular
            .FirstOrDefaultAsync(r => r.Id == id && (!yetki.Deger.HasValue || r.VeterinerId == yetki.Deger.Value));

        if (randevu == null)
        {
            return Result.Basarisiz(RandevuHata.Bulunamadi);
        }

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            return Result.Basarisiz(RandevuHata.GecersizDurumGecisi);
        }

        randevu.Durum = RandevuDurumu.Reddedildi;
        randevu.RedNedeni = trimmed;
        randevu.GuncellemeTarihi = SimdiLocal();

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<Result> TamamlaAsync(int id)
    {
        var yetki = await GetYonetimKapsamAsync();
        if (!yetki.BasariliMi)
        {
            return Result.Basarisiz(yetki.Hata!);
        }

        var randevu = await _db.Randevular
            .FirstOrDefaultAsync(r => r.Id == id && (!yetki.Deger.HasValue || r.VeterinerId == yetki.Deger.Value));

        if (randevu == null)
        {
            return Result.Basarisiz(RandevuHata.Bulunamadi);
        }

        if (randevu.Durum != RandevuDurumu.Onaylandi)
        {
            return Result.Basarisiz(RandevuHata.GecersizDurumGecisi);
        }

        var now = SimdiLocal();
        if (now < randevu.Baslangic)
        {
            return Result.Basarisiz(RandevuHata.BaslamadanTamamlanamaz);
        }

        randevu.Durum = RandevuDurumu.Tamamlandi;
        randevu.GuncellemeTarihi = now;

        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    // Returns null VeterinerId for Admin (any vet), or the logged-in vet's ID; fails for non-staff.
    private async Task<Result<int?>> GetYonetimKapsamAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            return Result<int?>.Basarisiz(RandevuHata.Yetkisiz);
        }

        if (_currentUser.IsAdmin)
        {
            return Result<int?>.Basari(null);
        }

        if (_currentUser.IsVeteriner)
        {
            var vetId = await _currentUser.GetVeterinerIdAsync();
            if (vetId.HasValue)
            {
                return Result<int?>.Basari(vetId.Value);
            }
        }

        return Result<int?>.Basarisiz(RandevuHata.Yetkisiz);
    }

    public async Task<VeterinerDashboardViewModel> GetVeterinerDashboardAsync()
    {
        var vetId = await _currentUser.GetVeterinerIdAsync();
        if (!vetId.HasValue)
        {
            return new VeterinerDashboardViewModel();
        }

        var now = SimdiLocal();
        var bugun = DateOnly.FromDateTime(now);
        var gunBaslangic = bugun.ToDateTime(TimeOnly.MinValue);
        var gunBitis = gunBaslangic.AddDays(1);

        var hekimAd = await _db.Veterinerler
            .AsNoTracking()
            .Where(v => v.Id == vetId.Value)
            .Select(v => v.AdSoyad)
            .FirstOrDefaultAsync() ?? string.Empty;

        var bekleyenSayisi = await _db.Randevular
            .AsNoTracking()
            .CountAsync(r => r.VeterinerId == vetId.Value && r.Durum == RandevuDurumu.Bekliyor);

        var bugunku = await _db.Randevular
            .AsNoTracking()
            .Where(r => r.VeterinerId == vetId.Value && r.Baslangic >= gunBaslangic && r.Baslangic < gunBitis)
            .OrderBy(r => r.Baslangic)
            .Select(r => new YonetimRandevuSatirViewModel
            {
                Id = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                EvcilHayvanAd = r.EvcilHayvan!.Ad,
                SahipAdSoyad = r.EvcilHayvan.Sahip!.AdSoyad,
                SahipTelefon = r.EvcilHayvan.Sahip.Telefon,
                HizmetId = r.HizmetId,
                HizmetAd = r.Hizmet!.Ad,
                VeterinerId = r.VeterinerId,
                VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                SahipNotu = r.SahipNotu,
                RedNedeni = r.RedNedeni,
                MuayeneNotuVar = r.MuayeneNotu != null,
                TamamlanabilirMi = r.Durum == RandevuDurumu.Onaylandi && r.Baslangic <= now
            })
            .ToListAsync();

        return new VeterinerDashboardViewModel
        {
            HekimAdSoyad = hekimAd,
            BugunkuSayisi = bugunku.Count,
            BekleyenSayisi = bekleyenSayisi,
            BugunkuRandevular = bugunku
        };
    }

    public async Task<List<YonetimRandevuSatirViewModel>> ListeleVeterinerRandevulariAsync(DateOnly? tarih, RandevuDurumu? durum)
    {
        var vetId = await _currentUser.GetVeterinerIdAsync();
        if (!vetId.HasValue)
        {
            return new List<YonetimRandevuSatirViewModel>();
        }

        var now = SimdiLocal();
        var query = _db.Randevular
            .AsNoTracking()
            .Where(r => r.VeterinerId == vetId.Value);

        if (tarih.HasValue)
        {
            var bas = tarih.Value.ToDateTime(TimeOnly.MinValue);
            var bit = bas.AddDays(1);
            query = query.Where(r => r.Baslangic >= bas && r.Baslangic < bit);
        }

        if (durum.HasValue)
        {
            query = query.Where(r => r.Durum == durum.Value);
        }

        return await query
            .OrderByDescending(r => r.Baslangic)
            .Select(r => new YonetimRandevuSatirViewModel
            {
                Id = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                EvcilHayvanAd = r.EvcilHayvan!.Ad,
                SahipAdSoyad = r.EvcilHayvan.Sahip!.AdSoyad,
                SahipTelefon = r.EvcilHayvan.Sahip.Telefon,
                HizmetId = r.HizmetId,
                HizmetAd = r.Hizmet!.Ad,
                VeterinerId = r.VeterinerId,
                VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                SahipNotu = r.SahipNotu,
                RedNedeni = r.RedNedeni,
                MuayeneNotuVar = r.MuayeneNotu != null,
                TamamlanabilirMi = r.Durum == RandevuDurumu.Onaylandi && r.Baslangic <= now
            })
            .ToListAsync();
    }

    public async Task<HastaGecmisiViewModel?> GetHastaGecmisiAsync(int evcilHayvanId)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return null;
        }

        if (!_currentUser.IsAdmin)
        {
            if (!_currentUser.IsVeteriner)
            {
                return null;
            }

            var vetId = await _currentUser.GetVeterinerIdAsync();
            if (!vetId.HasValue)
            {
                return null;
            }

            var iliskiliMi = await _db.Randevular
                .AsNoTracking()
                .AnyAsync(r => r.EvcilHayvanId == evcilHayvanId && r.VeterinerId == vetId.Value);

            if (!iliskiliMi)
            {
                return null;
            }
        }

        var bugun = DateOnly.FromDateTime(SimdiLocal());

        return await _db.EvcilHayvanlar
            .AsNoTracking()
            .Where(h => h.Id == evcilHayvanId)
            .Select(h => new HastaGecmisiViewModel
            {
                EvcilHayvanId = h.Id,
                Ad = h.Ad,
                Tur = h.Tur,
                Irk = h.Irk,
                DogumTarihi = h.DogumTarihi,
                Kilo = h.Kilo,
                FotografYolu = h.FotografYolu,
                SahipAdSoyad = h.Sahip!.AdSoyad,
                SahipTelefon = h.Sahip.Telefon,
                Asilar = h.AsiKayitlari
                    .OrderByDescending(a => a.YapildigiTarih)
                    .Select(a => new AsiKaydiSatirViewModel
                    {
                        Id = a.Id,
                        AsiAdi = a.AsiAdi,
                        YapildigiTarih = a.YapildigiTarih,
                        SonrakiDozTarihi = a.SonrakiDozTarihi,
                        VeterinerAdSoyad = a.Veteriner != null ? a.Veteriner.AdSoyad : null,
                        Notlar = a.Notlar,
                        YaklasanMi = a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value >= bugun
                    })
                    .ToList(),
                Randevular = h.Randevular
                    .OrderByDescending(r => r.Baslangic)
                    .Select(r => new HayvanRandevuSatirViewModel
                    {
                        Id = r.Id,
                        Baslangic = r.Baslangic,
                        Bitis = r.Bitis,
                        HizmetAd = r.Hizmet!.Ad,
                        VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                        Ucret = r.Ucret,
                        Durum = r.Durum,
                        RedNedeni = r.RedNedeni,
                        MuayeneNotu = r.MuayeneNotu != null ? new MuayeneNotuOzetViewModel
                        {
                            Bulgular = r.MuayeneNotu.Bulgular,
                            Tani = r.MuayeneNotu.Tani,
                            Tedavi = r.MuayeneNotu.Tedavi,
                            Notlar = r.MuayeneNotu.Notlar,
                            Tarih = r.MuayeneNotu.Tarih
                        } : null
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<RandevuOzetDto>> ListeleBenimRandevularimAsync(RandevuDurumu? durum = null)
    {
        if (!_currentUser.IsAuthenticated || string.IsNullOrEmpty(_currentUser.UserId))
        {
            return new List<RandevuOzetDto>();
        }

        var query = _db.Randevular
            .AsNoTracking()
            .Where(r => r.EvcilHayvan!.SahipId == _currentUser.UserId);

        if (durum.HasValue)
        {
            query = query.Where(r => r.Durum == durum.Value);
        }

        return await query
            .OrderByDescending(r => r.Baslangic)
            .Select(r => new RandevuOzetDto
            {
                Id = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                EvcilHayvanAd = r.EvcilHayvan!.Ad,
                HizmetId = r.HizmetId,
                HizmetAd = r.Hizmet!.Ad,
                VeterinerId = r.VeterinerId,
                VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                SahipNotu = r.SahipNotu,
                RedNedeni = r.RedNedeni,
                MuayeneNotuVar = r.MuayeneNotu != null
            })
            .ToListAsync();
    }

    public async Task<RandevuDetayDto?> GetBenimRandevuDetayAsync(int id)
    {
        if (!_currentUser.IsAuthenticated || string.IsNullOrEmpty(_currentUser.UserId))
        {
            return null;
        }

        return await _db.Randevular
            .AsNoTracking()
            .Where(r => r.Id == id && r.EvcilHayvan!.SahipId == _currentUser.UserId)
            .Select(r => new RandevuDetayDto
            {
                Id = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                EvcilHayvanAd = r.EvcilHayvan!.Ad,
                HizmetId = r.HizmetId,
                HizmetAd = r.Hizmet!.Ad,
                VeterinerId = r.VeterinerId,
                VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                SahipNotu = r.SahipNotu,
                RedNedeni = r.RedNedeni,
                OlusturmaTarihi = r.OlusturmaTarihi,
                MuayeneNotuVar = r.MuayeneNotu != null,
                MuayeneBulgular = r.MuayeneNotu != null ? r.MuayeneNotu.Bulgular : null,
                MuayeneTani = r.MuayeneNotu != null ? r.MuayeneNotu.Tani : null,
                MuayeneTedavi = r.MuayeneNotu != null ? r.MuayeneNotu.Tedavi : null,
                MuayeneNotlar = r.MuayeneNotu != null ? r.MuayeneNotu.Notlar : null,
                MuayeneTarih = r.MuayeneNotu != null ? r.MuayeneNotu.Tarih : null
            })
            .FirstOrDefaultAsync();
    }

    public async Task<RandevuDetayDto?> GetRandevuDetayYetkiliAsync(int id)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return null;
        }

        var query = _db.Randevular.AsNoTracking().Where(r => r.Id == id);

        if (_currentUser.IsAdmin)
        {
            // Admin can read any appointment.
        }
        else if (_currentUser.IsVeteriner)
        {
            var vetId = await _currentUser.GetVeterinerIdAsync();
            if (!vetId.HasValue) return null;
            query = query.Where(r => r.VeterinerId == vetId.Value);
        }
        else
        {
            query = query.Where(r => r.EvcilHayvan!.SahipId == _currentUser.UserId);
        }

        return await query
            .Select(r => new RandevuDetayDto
            {
                Id = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                EvcilHayvanAd = r.EvcilHayvan!.Ad,
                HizmetId = r.HizmetId,
                HizmetAd = r.Hizmet!.Ad,
                VeterinerId = r.VeterinerId,
                VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                SahipNotu = r.SahipNotu,
                RedNedeni = r.RedNedeni,
                OlusturmaTarihi = r.OlusturmaTarihi,
                MuayeneNotuVar = r.MuayeneNotu != null,
                MuayeneBulgular = r.MuayeneNotu != null ? r.MuayeneNotu.Bulgular : null,
                MuayeneTani = r.MuayeneNotu != null ? r.MuayeneNotu.Tani : null,
                MuayeneTedavi = r.MuayeneNotu != null ? r.MuayeneNotu.Tedavi : null,
                MuayeneNotlar = r.MuayeneNotu != null ? r.MuayeneNotu.Notlar : null,
                MuayeneTarih = r.MuayeneNotu != null ? r.MuayeneNotu.Tarih : null
            })
            .FirstOrDefaultAsync();
    }

    private sealed record BookingSnapshot(DateTime Bitis, int SureDakika, decimal Ucret);

    // Enforces rules (a) through (f) from AGENTS.md in one place.
    // When userId is null (Admin booking on behalf of a member), checks only that the pet exists.
    private async Task<Result<BookingSnapshot>> DogrulaBookingAsync(
        RandevuOlusturDto dto,
        string? userId,
        int? haricRandevuId)
    {
        var now = SimdiLocal();

        // Ownership check: the pet must belong to the booking user (or exist, for Admin).
        var hayvanVarMi = userId == null
            ? await _db.EvcilHayvanlar.AsNoTracking().AnyAsync(h => h.Id == dto.EvcilHayvanId)
            : await _db.EvcilHayvanlar.AsNoTracking().AnyAsync(h => h.Id == dto.EvcilHayvanId && h.SahipId == userId);

        if (!hayvanVarMi)
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.Bulunamadi);
        }

        // (a) Start must be in the future.
        if (dto.Baslangic <= now)
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.GecmisTarih);
        }

        // (b) Hizmet and Veteriner must be active, and the vet must offer this Hizmet.
        var hizmet = await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.Id == dto.HizmetId && h.AktifMi)
            .Select(h => new { h.Id, h.SureDakika, h.Ucret })
            .FirstOrDefaultAsync();

        if (hizmet == null)
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.HizmetVerilmiyor);
        }

        var vetHizmetiVeriyorMu = await _db.Veterinerler
            .AsNoTracking()
            .AnyAsync(v => v.Id == dto.VeterinerId && v.AktifMi && v.Hizmetler.Any(h => h.Id == dto.HizmetId));

        if (!vetHizmetiVeriyorMu)
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.HizmetVerilmiyor);
        }

        var bitis = dto.Baslangic.AddMinutes(hizmet.SureDakika);
        var gun = dto.Baslangic.DayOfWeek;

        // An appointment cannot cross midnight into the next day.
        if (DateOnly.FromDateTime(dto.Baslangic) != DateOnly.FromDateTime(bitis))
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.KlinikKapali);
        }

        var baslangicSaat = TimeOnly.FromDateTime(dto.Baslangic);
        var bitisSaat = TimeOnly.FromDateTime(bitis);

        // (c) Interval must be fully inside the clinic's working hours for that weekday (and clinic not closed).
        var klinikSaat = await _db.KlinikCalismaSaatleri
            .AsNoTracking()
            .Where(k => k.Gun == gun)
            .Select(k => new { k.AcilisSaati, k.KapanisSaati, k.KapaliMi })
            .FirstOrDefaultAsync();

        if (klinikSaat == null || klinikSaat.KapaliMi
            || baslangicSaat < klinikSaat.AcilisSaati
            || bitisSaat > klinikSaat.KapanisSaati)
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.KlinikKapali);
        }

        // (d) Interval must be fully inside ONE of the vet's availability windows for that weekday.
        var vetPencereleri = await _db.VeterinerMusaitlikler
            .AsNoTracking()
            .Where(m => m.VeterinerId == dto.VeterinerId && m.Gun == gun && m.BaslangicSaati < m.BitisSaati)
            .Select(m => new { m.BaslangicSaati, m.BitisSaati })
            .ToListAsync();

        var pencereIcinde = vetPencereleri.Any(w => baslangicSaat >= w.BaslangicSaati && bitisSaat <= w.BitisSaati);
        if (!pencereIcinde)
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.HekimMusaitDegil);
        }

        // (e) No overlap with the vet's Bekliyor/Onaylandi appointments.
        var hekimCakisma = await _db.Randevular
            .AsNoTracking()
            .AnyAsync(r => r.VeterinerId == dto.VeterinerId
                && (!haricRandevuId.HasValue || r.Id != haricRandevuId.Value)
                && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                && r.Baslangic < bitis
                && dto.Baslangic < r.Bitis);

        if (hekimCakisma)
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.HekimCakisma);
        }

        // (f) No overlap with the pet's Bekliyor/Onaylandi appointments.
        var hayvanCakisma = await _db.Randevular
            .AsNoTracking()
            .AnyAsync(r => r.EvcilHayvanId == dto.EvcilHayvanId
                && (!haricRandevuId.HasValue || r.Id != haricRandevuId.Value)
                && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                && r.Baslangic < bitis
                && dto.Baslangic < r.Bitis);

        if (hayvanCakisma)
        {
            return Result<BookingSnapshot>.Basarisiz(RandevuHata.HayvanCakisma);
        }

        return Result<BookingSnapshot>.Basari(new BookingSnapshot(bitis, hizmet.SureDakika, hizmet.Ucret));
    }

    public async Task<AdminRandevuListeViewModel> ListeleAdminRandevulariAsync(
        DateOnly? tarih,
        int? veterinerId,
        RandevuDurumu? durum,
        int sayfa = 1,
        int sayfaBoyutu = 15)
    {
        if (!_currentUser.IsAdmin)
        {
            return new AdminRandevuListeViewModel();
        }

        sayfa = Math.Max(1, sayfa);
        var now = SimdiLocal();

        var query = _db.Randevular.AsNoTracking().AsQueryable();

        if (tarih.HasValue)
        {
            var bas = tarih.Value.ToDateTime(TimeOnly.MinValue);
            var bit = bas.AddDays(1);
            query = query.Where(r => r.Baslangic >= bas && r.Baslangic < bit);
        }

        if (veterinerId.HasValue)
        {
            query = query.Where(r => r.VeterinerId == veterinerId.Value);
        }

        if (durum.HasValue)
        {
            query = query.Where(r => r.Durum == durum.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(r => r.Baslangic)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(r => new YonetimRandevuSatirViewModel
            {
                Id = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                EvcilHayvanAd = r.EvcilHayvan!.Ad,
                SahipAdSoyad = r.EvcilHayvan.Sahip!.AdSoyad,
                SahipTelefon = r.EvcilHayvan.Sahip.Telefon,
                HizmetId = r.HizmetId,
                HizmetAd = r.Hizmet!.Ad,
                VeterinerId = r.VeterinerId,
                VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                SahipNotu = r.SahipNotu,
                RedNedeni = r.RedNedeni,
                MuayeneNotuVar = r.MuayeneNotu != null,
                TamamlanabilirMi = r.Durum == RandevuDurumu.Onaylandi && r.Baslangic <= now
            })
            .ToListAsync();

        var veterinerler = await _db.Veterinerler
            .AsNoTracking()
            .OrderBy(v => v.AdSoyad)
            .Select(v => new SecimOgesiViewModel { Id = v.Id, Ad = v.AdSoyad })
            .ToListAsync();

        return new AdminRandevuListeViewModel
        {
            Tarih = tarih,
            VeterinerId = veterinerId,
            Durum = durum,
            Veterinerler = veterinerler,
            Sayfa = new PagedResult<YonetimRandevuSatirViewModel>
            {
                Items = items,
                Page = sayfa,
                PageSize = sayfaBoyutu,
                TotalCount = total
            }
        };
    }

    public async Task<RandevuDetayDto?> GetAdminRandevuDetayAsync(int id)
    {
        if (!_currentUser.IsAdmin)
        {
            return null;
        }

        return await _db.Randevular
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RandevuDetayDto
            {
                Id = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                EvcilHayvanAd = r.EvcilHayvan!.Ad,
                HizmetId = r.HizmetId,
                HizmetAd = r.Hizmet!.Ad,
                VeterinerId = r.VeterinerId,
                VeterinerAdSoyad = r.Veteriner!.AdSoyad,
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                SahipNotu = r.SahipNotu,
                RedNedeni = r.RedNedeni,
                OlusturmaTarihi = r.OlusturmaTarihi,
                MuayeneNotuVar = r.MuayeneNotu != null,
                MuayeneBulgular = r.MuayeneNotu != null ? r.MuayeneNotu.Bulgular : null,
                MuayeneTani = r.MuayeneNotu != null ? r.MuayeneNotu.Tani : null,
                MuayeneTedavi = r.MuayeneNotu != null ? r.MuayeneNotu.Tedavi : null,
                MuayeneNotlar = r.MuayeneNotu != null ? r.MuayeneNotu.Notlar : null,
                MuayeneTarih = r.MuayeneNotu != null ? r.MuayeneNotu.Tarih : null
            })
            .FirstOrDefaultAsync();
    }

    public async Task<AdminRandevuFormViewModel> GetAdminFormSeceneklerAsync(AdminRandevuFormViewModel? existing = null)
    {
        var model = existing ?? new AdminRandevuFormViewModel();

        model.Hayvanlar = await _db.EvcilHayvanlar
            .AsNoTracking()
            .OrderBy(h => h.Ad)
            .Select(h => new SecimOgesiViewModel
            {
                Id = h.Id,
                Ad = h.Ad + " (" + h.Sahip!.AdSoyad + ")"
            })
            .ToListAsync();

        model.Hizmetler = await _db.Hizmetler
            .AsNoTracking()
            .Where(h => h.AktifMi)
            .OrderBy(h => h.Ad)
            .Select(h => new HizmetKartViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                IkonAdi = h.IkonAdi
            })
            .ToListAsync();

        if (model.EvcilHayvanId == 0 && model.Hayvanlar.Count > 0)
        {
            model.EvcilHayvanId = model.Hayvanlar[0].Id;
        }

        if (model.HizmetId == 0 && model.Hizmetler.Count > 0)
        {
            model.HizmetId = model.Hizmetler[0].Id;
        }

        return model;
    }

    public async Task<Result<int>> AdminOlusturAsync(RandevuOlusturDto dto)
    {
        if (!_currentUser.IsAdmin)
        {
            return Result<int>.Basarisiz(RandevuHata.Yetkisiz);
        }

        var vetLock = GetVetLock(dto.VeterinerId);
        await vetLock.WaitAsync();
        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            var validasyon = await DogrulaBookingAsync(dto, userId: null, haricRandevuId: null);
            if (!validasyon.BasariliMi)
            {
                return Result<int>.Basarisiz(validasyon.Hata!);
            }

            var info = validasyon.Deger!;
            var now = SimdiLocal();

            var randevu = new Randevu
            {
                EvcilHayvanId = dto.EvcilHayvanId,
                HizmetId = dto.HizmetId,
                VeterinerId = dto.VeterinerId,
                Baslangic = dto.Baslangic,
                Bitis = info.Bitis,
                SureDakika = info.SureDakika,
                Ucret = info.Ucret,
                Durum = RandevuDurumu.Bekliyor,
                SahipNotu = string.IsNullOrWhiteSpace(dto.SahipNotu) ? null : dto.SahipNotu.Trim(),
                OlusturmaTarihi = now,
                GuncellemeTarihi = now
            };

            _db.Randevular.Add(randevu);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Result<int>.Basari(randevu.Id);
        }
        finally
        {
            vetLock.Release();
        }
    }

    public async Task<Result> AdminGuncelleAsync(int id, RandevuOlusturDto dto)
    {
        if (!_currentUser.IsAdmin)
        {
            return Result.Basarisiz(RandevuHata.Yetkisiz);
        }

        var existingVetId = await _db.Randevular
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => (int?)r.VeterinerId)
            .FirstOrDefaultAsync();

        if (!existingVetId.HasValue)
        {
            return Result.Basarisiz(RandevuHata.Bulunamadi);
        }

        var vetIdsToLock = existingVetId.Value == dto.VeterinerId
            ? new[] { dto.VeterinerId }
            : new[] { existingVetId.Value, dto.VeterinerId }.OrderBy(x => x).ToArray();

        var locks = vetIdsToLock.Select(GetVetLock).ToArray();
        foreach (var l in locks)
        {
            await l.WaitAsync();
        }

        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            var randevu = await _db.Randevular.FirstOrDefaultAsync(r => r.Id == id);
            if (randevu == null)
            {
                return Result.Basarisiz(RandevuHata.Bulunamadi);
            }

            var validasyon = await DogrulaBookingAsync(dto, userId: null, haricRandevuId: id);
            if (!validasyon.BasariliMi)
            {
                return Result.Basarisiz(validasyon.Hata!);
            }

            var info = validasyon.Deger!;
            randevu.EvcilHayvanId = dto.EvcilHayvanId;
            randevu.HizmetId = dto.HizmetId;
            randevu.VeterinerId = dto.VeterinerId;
            randevu.Baslangic = dto.Baslangic;
            randevu.Bitis = info.Bitis;
            randevu.SureDakika = info.SureDakika;
            randevu.Ucret = info.Ucret;
            randevu.SahipNotu = string.IsNullOrWhiteSpace(dto.SahipNotu) ? null : dto.SahipNotu.Trim();
            randevu.GuncellemeTarihi = SimdiLocal();

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Result.Basari();
        }
        finally
        {
            for (var i = locks.Length - 1; i >= 0; i--)
            {
                locks[i].Release();
            }
        }
    }

    public async Task<Result> AdminSilAsync(int id)
    {
        if (!_currentUser.IsAdmin)
        {
            return Result.Basarisiz(RandevuHata.Yetkisiz);
        }

        var randevu = await _db.Randevular.FirstOrDefaultAsync(r => r.Id == id);
        if (randevu == null)
        {
            return Result.Basarisiz(RandevuHata.Bulunamadi);
        }

        _db.Randevular.Remove(randevu);
        await _db.SaveChangesAsync();
        return Result.Basari();
    }
}
