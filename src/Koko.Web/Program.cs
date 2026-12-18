using Koko.Web.Authentication;
using Koko.Web.Data;
using Koko.Web.Data.Seed;
using Koko.Web;
using Koko.Web.Localization;
using Koko.Web.Services;
using Koko.Web.Models.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using ModelContextProtocol.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Database: SQL Server connection string comes from appsettings.json
// (user-secrets can override it for a server with a password).
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

// Identity: users + roles. The password policy is relaxed on purpose (admin password is "sau").
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 3;
        options.Password.RequireDigit = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

// API and MCP endpoints must return 401/403 JSON (ProblemDetails), never redirect to the HTML login page.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = async ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api") || ctx.Request.Path.StartsWithSegments("/mcp"))
        {
            if (ctx.Response.HasStarted) return;
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ctx.Response.Headers.WWWAuthenticate = "Bearer realm=\"KokoApi\"";
            await ctx.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Unauthorized",
                Detail = "Authentication is required."
            });
            return;
        }
        ctx.Response.Redirect(ctx.RedirectUri);
    };

    options.Events.OnRedirectToAccessDenied = async ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api") || ctx.Request.Path.StartsWithSegments("/mcp"))
        {
            if (ctx.Response.HasStarted) return;
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            await ctx.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Forbidden",
                Detail = "You do not have permission to access this resource."
            });
            return;
        }
        ctx.Response.Redirect(ctx.RedirectUri);
    };
});

// Personal access token authentication ("Authorization: Bearer koko_...") + ApiAccess policy (Cookie OR KokoToken).
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, KokoTokenAuthenticationHandler>(
        KokoTokenAuthenticationDefaults.AuthenticationScheme, _ => { });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(KokoTokenAuthenticationDefaults.ApiAccessPolicy, policy =>
    {
        policy.AddAuthenticationSchemes(
            IdentityConstants.ApplicationScheme,
            KokoTokenAuthenticationDefaults.AuthenticationScheme);
        policy.RequireAuthenticatedUser();
    });

    // MCP server accepts ONLY Bearer personal access tokens (KokoToken scheme).
    options.AddPolicy(KokoTokenAuthenticationDefaults.McpAccessPolicy, policy =>
    {
        policy.AddAuthenticationSchemes(KokoTokenAuthenticationDefaults.AuthenticationScheme);
        policy.RequireAuthenticatedUser();
    });
});

// Current user abstraction (used by all Services across MVC, API, and MCP)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpContextCurrentUser>();

// Public read, contact, file upload & admin dashboard services
builder.Services.AddScoped<IKlinikOkumaService, KlinikOkumaService>();
builder.Services.AddScoped<IIletisimService, IletisimService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
builder.Services.AddScoped<IHizmetYonetimService, HizmetYonetimService>();
builder.Services.AddScoped<IUzmanlikYonetimService, UzmanlikYonetimService>();
builder.Services.AddScoped<IKlinikAyarService, KlinikAyarService>();
builder.Services.AddScoped<IVeterinerService, VeterinerService>();
builder.Services.AddScoped<IVeterinerMusaitlikService, VeterinerMusaitlikService>();
builder.Services.AddScoped<IIcerikYonetimService, IcerikYonetimService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IEvcilHayvanService, EvcilHayvanService>();
builder.Services.AddScoped<IAsiKaydiService, AsiKaydiService>();
builder.Services.AddScoped<IRandevuService, RandevuService>();
builder.Services.AddScoped<IMuayeneNotuService, MuayeneNotuService>();
builder.Services.AddScoped<IKisiselErisimAnahtariService, KisiselErisimAnahtariService>();
builder.Services.AddScoped<IRaporService, RaporService>();
builder.Services.Configure<SmtpAyarlari>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<IEpostaGonderici, SmtpEpostaGonderici>();

// Localization: texts come from Localization/Resources/SharedResource*.resx
builder.Services.AddLocalization(options => options.ResourcesPath = "Localization/Resources");

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
    {
        // Read decimals (Kilo, Ucret) with the invariant culture in every language.
        options.ModelBinderProviders.Insert(0, new InvariantDecimalModelBinderProvider());
    })
    .AddViewLocalization()
    // Validation messages (ErrorMessage = "Key") are looked up in SharedResource too.
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource)));
builder.Services.AddRazorPages(); // needed for the Identity UI pages

// MCP Server (official ModelContextProtocol.AspNetCore SDK) with Streamable HTTP transport at /mcp.
// StatefulForInitializeClients supports both 2025-xx clients (VS Code / MCP Inspector GET SSE stream + Mcp-Session-Id)
// and 2026-07+ stateless clients on the same endpoint.
builder.Services.AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.SessionMode = HttpServerSessionMode.StatefulForInitializeClients;
    })
    .WithToolsFromAssembly();

// OpenAPI document (/openapi/v1.json) + Bearer koko_ security scheme for Swagger UI (/api-docs)
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "KOKO Veteriner Kliniği REST API";
        document.Info.Version = "v1";
        document.Info.Description = "KOKO Veteriner Kliniği randevu, hekim, aşı ve raporlama API uçları.";

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "koko_token",
            Description = "Kişisel erişim anahtarınızı girin (koko_...)."
        };

        document.Security ??= new List<OpenApiSecurityRequirement>();
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
        });

        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Migrate the database and seed roles + admin before handling requests.
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Pick the language for each request. Turkish is the default; only the cookie is used.
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(AppCultures.Default)
    .AddSupportedCultures(AppCultures.Supported)
    .AddSupportedUICultures(AppCultures.Supported);
localizationOptions.RequestCultureProviders.Clear();
localizationOptions.RequestCultureProviders.Add(new CookieRequestCultureProvider());
app.UseRequestLocalization(localizationOptions);

// Friendly localized 404/500 pages for browser requests only (API and MCP stay pure JSON).
app.UseWhen(
    ctx => !ctx.Request.Path.StartsWithSegments("/api") && !ctx.Request.Path.StartsWithSegments("/mcp"),
    branch => branch.UseStatusCodePagesWithReExecute("/Home/StatusCodePage", "?code={0}"));

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "api-docs";
    options.SwaggerEndpoint("/openapi/v1.json", "KOKO Veteriner Kliniği API v1");
});

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages().WithStaticAssets();

// Streamable HTTP MCP endpoint protected strictly by KokoToken scheme.
app.MapMcp("/mcp").RequireAuthorization(KokoTokenAuthenticationDefaults.McpAccessPolicy);


app.Run();
