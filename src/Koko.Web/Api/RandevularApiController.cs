using Koko.Web.Authentication;
using Koko.Web.Dtos;
using Koko.Web.Localization;
using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Koko.Web.Api;

[ApiController]
[Route("api/randevular")]
[Authorize(Policy = KokoTokenAuthenticationDefaults.ApiAccessPolicy)]
public class RandevularApiController : ControllerBase
{
    private readonly IRandevuService _randevuService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public RandevularApiController(IRandevuService randevuService, IStringLocalizer<SharedResource> localizer)
    {
        _randevuService = randevuService;
        _localizer = localizer;
    }

    // GET /api/randevular/{id} (owner, appointment's vet, or Admin; 404 otherwise)
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RandevuDetayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RandevuDetayDto>> GetById(int id)
    {
        var detay = await _randevuService.GetRandevuDetayYetkiliAsync(id);
        if (detay == null)
        {
            return Problem(
                title: "Not Found",
                detail: "Appointment was not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(detay);
    }

    // E) POST /api/randevular (Uye) -> 201 + Location + DTO; 400 validation; 409 on conflict
    [HttpPost]
    [Authorize(Policy = KokoTokenAuthenticationDefaults.ApiAccessPolicy, Roles = Roles.Uye)]
    [ProducesResponseType(typeof(RandevuDetayDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RandevuDetayDto>> Create([FromBody] RandevuOlusturDto dto)
    {
        var res = await _randevuService.OlusturAsync(dto);
        if (!res.BasariliMi)
        {
            var code = res.Hata?.ToString() ?? "Error";
            var message = res.Hata!.ToDisplayName(_localizer);

            var statusCode = res.Hata switch
            {
                RandevuHata.HekimCakisma or RandevuHata.HayvanCakisma => StatusCodes.Status409Conflict,
                RandevuHata.Bulunamadi => StatusCodes.Status404NotFound,
                RandevuHata.Yetkisiz => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status400BadRequest
            };

            return Problem(
                title: code,
                detail: message,
                statusCode: statusCode,
                extensions: new Dictionary<string, object?> { ["errorCode"] = code });
        }

        var created = await _randevuService.GetRandevuDetayYetkiliAsync(res.Deger);
        return CreatedAtAction(nameof(GetById), new { id = res.Deger }, created);
    }
}
