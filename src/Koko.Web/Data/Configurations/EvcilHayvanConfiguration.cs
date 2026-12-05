using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class EvcilHayvanConfiguration : IEntityTypeConfiguration<EvcilHayvan>
{
    public void Configure(EntityTypeBuilder<EvcilHayvan> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Ad).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Irk).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Kilo).HasPrecision(10, 2);
        builder.Property(p => p.FotografYolu).HasMaxLength(300);
        builder.Property(p => p.SahipId).IsRequired();

        builder.HasIndex(p => p.SahipId);

        builder.HasOne(p => p.Sahip)
            .WithMany(u => u.EvcilHayvanlar)
            .HasForeignKey(p => p.SahipId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
