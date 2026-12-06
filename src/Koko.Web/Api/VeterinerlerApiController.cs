using System.Globalization;
using Koko.Web.Dtos;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koko.Web.Api;

[ApiController]
[Route("api/veterinerler")]
[AllowAnonymous]
public class VeterinerlerApiController : ControllerBase
{
    private readonly IRaporService _raporService;
    private readonly IRandevuService _randevuService;

    public VeterinerlerApiController(IRaporService raporService, IRandevuService randevuService)
    {
        _raporService = raporService;
        _randevuService = randevuService;
    }

    // A) GET /api/veterinerler?uzmanlik=&hizmetId=
    [HttpGet]
    [ProducesResponseType(typeof(List<VeterinerApiDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<VeterinerApiDto>>> GetVeterinerler(
        [FromQuery] string? uzmanlik = null,
        [FromQuery] int? hizmetId = null)
    {
        var result = await _raporService.ListeleVeterinerlerAsync(uzmanlik, hizmetId);
        return Ok(result);
    }

    // B) GET /api/veterinerler/uygun?hizmetId=&tarih=yyyy-MM-dd
    [HttpGet("uygun")]
    [ProducesResponseType(typeof(List<UygunSaatlerApiDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<UygunSaatlerApiDto>>> GetUygunVeterinerler(
        [FromQuery] int? hizmetId,
        [FromQuery] string? tarih)
    {
        if (!hizmetId.HasValue || hizmetId.Value <= 0)
        {
            return Problem(
                title: "Invalid service ID",
                detail: "Query parameter 'hizmetId' must be a positive integer.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        if (string.IsNullOrWhiteSpace(tarih) ||
            !DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            return Problem(
                title: "Invalid date",
                detail: "Query parameter 'tarih' is required in yyyy-MM-dd format.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        if (!await _raporService.HizmetAktifMiAsync(hizmetId.Value))
        {
            return Problem(
                title: "Service not found",
                detail: $"Active service with id {hizmetId.Value} was not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var slots = await _randevuService.GetUygunSaatlerAsync(hizmetId.Value, parsedDate);
        var dto = slots.Select(v => new UygunSaatlerApiDto
        {
            VeterinerId = v.VeterinerId,
            AdSoyad = v.AdSoyad,
            Unvan = v.Unvan,
            Saatler = v.Saatler.Select(s => s.ToString("HH:mm", CultureInfo.InvariantCulture)).ToList()
        }).ToList();

        return Ok(dto);
    }
}
