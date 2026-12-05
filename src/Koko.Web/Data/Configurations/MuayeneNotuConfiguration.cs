using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class MuayeneNotuConfiguration : IEntityTypeConfiguration<MuayeneNotu>
{
    public void Configure(EntityTypeBuilder<MuayeneNotu> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Bulgular).IsRequired().HasMaxLength(2000);
        builder.Property(m => m.Tani).IsRequired().HasMaxLength(1000);
        builder.Property(m => m.Tedavi).IsRequired().HasMaxLength(2000);
        builder.Property(m => m.Notlar).HasMaxLength(2000);

        // 1-1 unique relationship with Randevu.
        builder.HasIndex(m => m.RandevuId).IsUnique();

        builder.HasOne(m => m.Randevu)
            .WithOne(r => r.MuayeneNotu)
            .HasForeignKey<MuayeneNotu>(m => m.RandevuId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
