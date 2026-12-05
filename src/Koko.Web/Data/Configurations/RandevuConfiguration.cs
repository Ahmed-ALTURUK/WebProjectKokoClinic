using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class RandevuConfiguration : IEntityTypeConfiguration<Randevu>
{
    public void Configure(EntityTypeBuilder<Randevu> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Ucret).HasPrecision(10, 2);
        builder.Property(r => r.SahipNotu).HasMaxLength(1000);
        builder.Property(r => r.RedNedeni).HasMaxLength(500);

        // Fast conflict lookup indexes for vet and pet schedules.
        builder.HasIndex(r => new { r.VeterinerId, r.Baslangic });
        builder.HasIndex(r => new { r.EvcilHayvanId, r.Baslangic });

        // Restrict on all three history relationships so appointments are never wiped out by cascade delete.
        builder.HasOne(r => r.EvcilHayvan)
            .WithMany(p => p.Randevular)
            .HasForeignKey(r => r.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Hizmet)
            .WithMany(h => h.Randevular)
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Veteriner)
            .WithMany(v => v.Randevular)
            .HasForeignKey(r => r.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
