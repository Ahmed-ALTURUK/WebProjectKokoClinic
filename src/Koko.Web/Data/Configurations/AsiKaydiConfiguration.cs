using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class AsiKaydiConfiguration : IEntityTypeConfiguration<AsiKaydi>
{
    public void Configure(EntityTypeBuilder<AsiKaydi> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.AsiAdi).IsRequired().HasMaxLength(150);
        builder.Property(a => a.Notlar).HasMaxLength(1000);

        // Vaccines belong to a pet (Cascade is safe; pets with appointments cannot be deleted anyway due to Randevu Restrict).
        builder.HasOne(a => a.EvcilHayvan)
            .WithMany(p => p.AsiKayitlari)
            .HasForeignKey(a => a.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Veteriner)
            .WithMany(v => v.AsiKayitlari)
            .HasForeignKey(a => a.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
