using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class HizmetConfiguration : IEntityTypeConfiguration<Hizmet>
{
    public void Configure(EntityTypeBuilder<Hizmet> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Ad).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Aciklama).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.IkonAdi).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Ucret).HasPrecision(10, 2);
    }
}
