using System.Security.Cryptography;
using System.Text;
using Koko.Web.Data;
using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Koko.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Services;

public class KisiselErisimAnahtariService : IKisiselErisimAnahtariService
{
    public const string TokenPrefix = "koko_";

    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _timeProvider;

    public KisiselErisimAnahtariService(AppDbContext db, ICurrentUser currentUser, TimeProvider? timeProvider = null)
    {
        _db = db;
        _currentUser = currentUser;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    // SHA-256 hex digest (64 lowercase hex chars). Plain tokens are never stored in the database.
    public static string HashToken(string plainToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainToken));
        return Convert.ToHexStringLower(bytes);
    }

    // Format: "koko_" + 32 random bytes encoded as base64url (no padding).
    private static string GeneratePlainToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(32);
        var base64Url = Convert.ToBase64String(randomBytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
        return TokenPrefix + base64Url;
    }

    public async Task<List<ErisimAnahtariItemViewModel>> ListeleBenimAnahtarlarimAsync()
    {
        if (!_currentUser.IsAuthenticated || string.IsNullOrEmpty(_currentUser.UserId))
        {
            return new List<ErisimAnahtariItemViewModel>();
        }

        return await _db.KisiselErisimAnahtarlari
            .AsNoTracking()
            .Where(t => t.KullaniciId == _currentUser.UserId)
            .OrderByDescending(t => t.OlusturmaTarihi)
            .Select(t => new ErisimAnahtariItemViewModel
            {
                Id = t.Id,
                Ad = t.Ad,
                Onek = t.Onek,
                OlusturmaTarihi = t.OlusturmaTarihi,
                SonKullanimTarihi = t.SonKullanimTarihi,
                IptalMi = t.IptalMi
            })
            .ToListAsync();
    }

    public async Task<Result<YeniErisimAnahtariViewModel>> OlusturAsync(string ad)
    {
        if (!_currentUser.IsAuthenticated || string.IsNullOrEmpty(_currentUser.UserId))
        {
            return Result<YeniErisimAnahtariViewModel>.Basarisiz(YonetimHata.Bulunamadi);
        }

        var trimmed = ad?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(trimmed) || trimmed.Length > 100)
        {
            return Result<YeniErisimAnahtariViewModel>.Basarisiz(YonetimHata.GecersizVeri);
        }

        var plainToken = GeneratePlainToken();
        var hash = HashToken(plainToken);
        var onek = plainToken[..8];
        var now = _timeProvider.GetLocalNow().DateTime;

        var entity = new KisiselErisimAnahtari
        {
            KullaniciId = _currentUser.UserId,
            Ad = trimmed,
            TokenHash = hash,
            Onek = onek,
            OlusturmaTarihi = now,
            IptalMi = false
        };

        _db.KisiselErisimAnahtarlari.Add(entity);
        await _db.SaveChangesAsync();

        return Result<YeniErisimAnahtariViewModel>.Basari(new YeniErisimAnahtariViewModel
        {
            Id = entity.Id,
            Ad = entity.Ad,
            Onek = entity.Onek,
            AcikAnahtar = plainToken
        });
    }

    public async Task<Result> IptalEtAsync(int id)
    {
        if (!_currentUser.IsAuthenticated || string.IsNullOrEmpty(_currentUser.UserId))
        {
            return Result.Basarisiz(YonetimHata.Bulunamadi);
        }

        var token = await _db.KisiselErisimAnahtarlari
            .FirstOrDefaultAsync(t => t.Id == id && t.KullaniciId == _currentUser.UserId);

        if (token == null)
        {
            return Result.Basarisiz(YonetimHata.Bulunamadi);
        }

        token.IptalMi = true;
        await _db.SaveChangesAsync();
        return Result.Basari();
    }

    public async Task<string?> DogrulaVeKullanAsync(string plainToken)
    {
        if (string.IsNullOrWhiteSpace(plainToken) || !plainToken.StartsWith(TokenPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        var hash = HashToken(plainToken);
        var token = await _db.KisiselErisimAnahtarlari
            .FirstOrDefaultAsync(t => t.TokenHash == hash && !t.IptalMi);

        if (token == null)
        {
            return null;
        }

        token.SonKullanimTarihi = _timeProvider.GetLocalNow().DateTime;
        await _db.SaveChangesAsync();
        return token.KullaniciId;
    }
}
