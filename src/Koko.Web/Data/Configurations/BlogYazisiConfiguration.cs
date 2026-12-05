using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class BlogYazisiConfiguration : IEntityTypeConfiguration<BlogYazisi>
{
    public void Configure(EntityTypeBuilder<BlogYazisi> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Baslik).IsRequired().HasMaxLength(200);
        builder.Property(b => b.Ozet).IsRequired().HasMaxLength(500);
        builder.Property(b => b.Icerik).IsRequired();
        builder.Property(b => b.GorselYolu).HasMaxLength(300);
    }
}
