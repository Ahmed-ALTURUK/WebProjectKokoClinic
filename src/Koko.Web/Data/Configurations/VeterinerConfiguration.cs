using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class VeterinerConfiguration : IEntityTypeConfiguration<Veteriner>
{
    public void Configure(EntityTypeBuilder<Veteriner> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.AdSoyad).IsRequired().HasMaxLength(100);
        builder.Property(v => v.Unvan).IsRequired().HasMaxLength(100);
        builder.Property(v => v.Biyografi).IsRequired().HasMaxLength(2000);
        builder.Property(v => v.FotografYolu).HasMaxLength(300);
        builder.Property(v => v.KullaniciId).IsRequired();

        // 1-1 with ApplicationUser; Restrict prevents deleting a user who has vet history.
        builder.HasIndex(v => v.KullaniciId).IsUnique();
        builder.HasOne(v => v.Kullanici)
            .WithOne(u => u.Veteriner)
            .HasForeignKey<Veteriner>(v => v.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // Many-to-many join table: VeterinerHizmet
        builder.HasMany(v => v.Hizmetler)
            .WithMany(h => h.Veterinerler)
            .UsingEntity<Dictionary<string, object>>(
                "VeterinerHizmet",
                right => right.HasOne<Hizmet>().WithMany().HasForeignKey("HizmetId").OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Veteriner>().WithMany().HasForeignKey("VeterinerId").OnDelete(DeleteBehavior.Cascade),
                join => join.HasKey("VeterinerId", "HizmetId"));

        // Many-to-many join table: VeterinerUzmanlik
        builder.HasMany(v => v.UzmanlikAlanlari)
            .WithMany(u => u.Veterinerler)
            .UsingEntity<Dictionary<string, object>>(
                "VeterinerUzmanlik",
                right => right.HasOne<UzmanlikAlani>().WithMany().HasForeignKey("UzmanlikAlaniId").OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Veteriner>().WithMany().HasForeignKey("VeterinerId").OnDelete(DeleteBehavior.Cascade),
                join => join.HasKey("VeterinerId", "UzmanlikAlaniId"));
    }
}
