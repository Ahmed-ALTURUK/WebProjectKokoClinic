using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class SssConfiguration : IEntityTypeConfiguration<Sss>
{
    public void Configure(EntityTypeBuilder<Sss> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Soru).IsRequired().HasMaxLength(300);
        builder.Property(s => s.Cevap).IsRequired().HasMaxLength(2000);
    }
}
