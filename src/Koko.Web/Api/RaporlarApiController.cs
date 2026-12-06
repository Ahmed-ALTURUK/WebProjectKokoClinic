using System.Globalization;
using Koko.Web.Authentication;
using Koko.Web.Dtos;
using Koko.Web.Models;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Api;

[ApiController]
[Route("api/raporlar")]
[Authorize(Policy = KokoTokenAuthenticationDefaults.ApiAccessPolicy, Roles = Roles.Admin)]
public class RaporlarApiController : ControllerBase
{
    private readonly IRaporService _raporService;

    public RaporlarApiController(IRaporService raporService)
    {
        _raporService = raporService;
    }

    // D) GET /api/raporlar/hizmetler?baslangic=yyyy-MM-dd&bitis=yyyy-MM-dd (Admin only)
    [HttpGet("hizmetler")]
    [ProducesResponseType(typeof(HizmetRaporuApiDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<HizmetRaporuApiDto>> GetHizmetRaporu(
        [FromQuery] string? baslangic = null,
        [FromQuery] string? bitis = null)
    {
        DateOnly? bas = null;
        DateOnly? bit = null;

        if (!string.IsNullOrWhiteSpace(baslangic))
        {
            if (!DateOnly.TryParseExact(baslangic, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            {
                return Problem(
                    title: "Invalid start date",
                    detail: "Query parameter 'baslangic' must be in yyyy-MM-dd format.",
                    statusCode: StatusCodes.Status400BadRequest);
            }
            bas = d;
        }

        if (!string.IsNullOrWhiteSpace(bitis))
        {
            if (!DateOnly.TryParseExact(bitis, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            {
                return Problem(
                    title: "Invalid end date",
                    detail: "Query parameter 'bitis' must be in yyyy-MM-dd format.",
                    statusCode: StatusCodes.Status400BadRequest);
            }
            bit = d;
        }

        if (bas.HasValue && bit.HasValue && bit.Value < bas.Value)
        {
            return Problem(
                title: "Invalid date range",
                detail: "'bitis' cannot be earlier than 'baslangic'.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var report = await _raporService.GetHizmetRaporuAsync(bas, bit);
        return Ok(report);
    }
}
