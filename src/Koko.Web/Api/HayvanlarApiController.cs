using Koko.Web.Authentication;
using Koko.Web.Dtos;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Api;

[ApiController]
[Route("api/hayvanlar")]
[Authorize(Policy = KokoTokenAuthenticationDefaults.ApiAccessPolicy)]
public class HayvanlarApiController : ControllerBase
{
    private readonly IAsiKaydiService _asiService;

    public HayvanlarApiController(IAsiKaydiService asiService)
    {
        _asiService = asiService;
    }

    // C) GET /api/hayvanlar/{id}/asilar
    // Returns 404 if pet does not exist OR caller is not owner / related vet / admin (do not reveal existence).
    [HttpGet("{id:int}/asilar")]
    [ProducesResponseType(typeof(HayvanAsilarApiDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HayvanAsilarApiDto>> GetAsilar(int id)
    {
        var asilar = await _asiService.GetHayvanAsilariAsync(id);
        if (asilar == null)
        {
            return Problem(
                title: "Not Found",
                detail: "Pet was not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var gecmis = asilar.Select(a => new AsiKaydiApiDto
        {
            Id = a.Id,
            AsiAdi = a.AsiAdi,
            YapildigiTarih = a.YapildigiTarih,
            SonrakiDozTarihi = a.SonrakiDozTarihi,
            VeterinerAdSoyad = a.VeterinerAdSoyad,
            Notlar = a.Notlar
        }).ToList();

        var yaklasan = asilar
            .Where(a => a.YaklasanMi)
            .OrderBy(a => a.SonrakiDozTarihi)
            .Select(a => new AsiKaydiApiDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                VeterinerAdSoyad = a.VeterinerAdSoyad,
                Notlar = a.Notlar
            }).ToList();

        return Ok(new HayvanAsilarApiDto
        {
            EvcilHayvanId = id,
            Gecmis = gecmis,
            Yaklasan = yaklasan
        });
    }
}
