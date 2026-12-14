using System.Security.Claims;
using System.Text.Encodings.Web;
using Koko.Web.Models.Entities;
using Koko.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;

namespace Koko.Web.Authentication;

public static class KokoTokenAuthenticationDefaults
{
    public const string AuthenticationScheme = "KokoToken";
    public const string ApiAccessPolicy = "ApiAccess";
    public const string McpAccessPolicy = "McpAccess";
}

// Authenticates "Authorization: Bearer koko_..." personal access tokens against SHA-256 hashes in DB.
// Maps the token to the owning ApplicationUser + Identity roles and updates SonKullanimTarihi.
public class KokoTokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IKisiselErisimAnahtariService _tokenService;
    private readonly UserManager<ApplicationUser> _userManager;

    public KokoTokenAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IKisiselErisimAnahtariService tokenService,
        UserManager<ApplicationUser> userManager)
        : base(options, logger, encoder)
    {
        _tokenService = tokenService;
        _userManager = userManager;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var headerValues))
        {
            return AuthenticateResult.NoResult();
        }

        var header = headerValues.ToString();
        const string bearerPrefix = "Bearer ";
        if (!header.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.NoResult();
        }

        var plainToken = header[bearerPrefix.Length..].Trim();
        if (string.IsNullOrEmpty(plainToken))
        {
            return AuthenticateResult.Fail("Missing bearer token.");
        }

        var userId = await _tokenService.DogrulaVeKullanAsync(plainToken);
        if (string.IsNullOrEmpty(userId))
        {
            return AuthenticateResult.Fail("Invalid or revoked access token.");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return AuthenticateResult.Fail("Token owner not found.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        if (Response.HasStarted) return;

        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.WWWAuthenticate = "Bearer realm=\"KokoApi\"";
        await Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Unauthorized",
            Detail = "Valid authentication (Cookie or Bearer koko_ token) is required."
        });
    }

    protected override async Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        if (Response.HasStarted) return;

        Response.StatusCode = StatusCodes.Status403Forbidden;
        await Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Forbidden",
            Detail = "You do not have permission to access this resource."
        });
    }
}
