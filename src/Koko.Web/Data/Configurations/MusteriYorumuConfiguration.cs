using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class MusteriYorumuConfiguration : IEntityTypeConfiguration<MusteriYorumu>
{
    public void Configure(EntityTypeBuilder<MusteriYorumu> builder)
    {
        builder.HasKey(y => y.Id);
        builder.Property(y => y.AdSoyad).IsRequired().HasMaxLength(100);
        builder.Property(y => y.Yorum).IsRequired().HasMaxLength(1000);
    }
}
