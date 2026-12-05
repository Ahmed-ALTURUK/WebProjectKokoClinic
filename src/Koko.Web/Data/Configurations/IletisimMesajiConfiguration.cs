using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class IletisimMesajiConfiguration : IEntityTypeConfiguration<IletisimMesaji>
{
    public void Configure(EntityTypeBuilder<IletisimMesaji> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.AdSoyad).IsRequired().HasMaxLength(100);
        builder.Property(i => i.Eposta).IsRequired().HasMaxLength(150);
        builder.Property(i => i.Konu).IsRequired().HasMaxLength(200);
        builder.Property(i => i.Mesaj).IsRequired().HasMaxLength(2000);
    }
}
