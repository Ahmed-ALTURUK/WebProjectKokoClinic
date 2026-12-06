using Koko.Web.Data;
using Koko.Web.Data.Seed;
using Koko.Web;
using Koko.Web.Localization;
using Koko.Web.Services;
using Koko.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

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
}

app.UseHttpsRedirection();

// Pick the language for each request. Turkish is the default; only the cookie is used.
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(AppCultures.Default)
    .AddSupportedCultures(AppCultures.Supported)
    .AddSupportedUICultures(AppCultures.Supported);
localizationOptions.RequestCultureProviders.Clear();
localizationOptions.RequestCultureProviders.Add(new CookieRequestCultureProvider());
app.UseRequestLocalization(localizationOptions);

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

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


app.Run();
