using Koko.Web.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Data;

// IdentityDbContext adds the Identity tables (users, roles, ...) to our database.
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<KisiselErisimAnahtari> KisiselErisimAnahtarlari => Set<KisiselErisimAnahtari>();
    public DbSet<KlinikBilgi> KlinikBilgiler => Set<KlinikBilgi>();
    public DbSet<KlinikCalismaSaati> KlinikCalismaSaatleri => Set<KlinikCalismaSaati>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<UzmanlikAlani> UzmanlikAlanlari => Set<UzmanlikAlani>();
    public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
    public DbSet<VeterinerMusaitlik> VeterinerMusaitlikler => Set<VeterinerMusaitlik>();
    public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Randevu> Randevular => Set<Randevu>();
    public DbSet<MuayeneNotu> MuayeneNotlari => Set<MuayeneNotu>();
    public DbSet<BlogYazisi> BlogYazilari => Set<BlogYazisi>();
    public DbSet<Sss> Sssler => Set<Sss>();
    public DbSet<MusteriYorumu> MusteriYorumlari => Set<MusteriYorumu>();
    public DbSet<GaleriFoto> GaleriFotolar => Set<GaleriFoto>();
    public DbSet<IletisimMesaji> IletisimMesajlari => Set<IletisimMesaji>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Loads all IEntityTypeConfiguration<T> classes in Data/Configurations.
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
