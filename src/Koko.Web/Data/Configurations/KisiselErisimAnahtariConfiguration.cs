using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class KisiselErisimAnahtariConfiguration : IEntityTypeConfiguration<KisiselErisimAnahtari>
{
    public void Configure(EntityTypeBuilder<KisiselErisimAnahtari> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.KullaniciId).IsRequired();
        builder.Property(x => x.Ad).IsRequired().HasMaxLength(100);
        builder.Property(x => x.TokenHash).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Onek).IsRequired().HasMaxLength(8);

        builder.HasIndex(x => x.TokenHash).IsUnique();

        builder.HasOne(x => x.Kullanici)
            .WithMany(u => u.ErisimAnahtarlari)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
