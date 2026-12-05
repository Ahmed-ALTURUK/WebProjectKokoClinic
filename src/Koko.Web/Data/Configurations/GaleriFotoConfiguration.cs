using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class GaleriFotoConfiguration : IEntityTypeConfiguration<GaleriFoto>
{
    public void Configure(EntityTypeBuilder<GaleriFoto> builder)
    {
        builder.HasKey(g => g.Id);
        builder.Property(g => g.Baslik).IsRequired().HasMaxLength(150);
        builder.Property(g => g.GorselYolu).IsRequired().HasMaxLength(300);
    }
}
