using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class UzmanlikAlaniConfiguration : IEntityTypeConfiguration<UzmanlikAlani>
{
    public void Configure(EntityTypeBuilder<UzmanlikAlani> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Ad).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.Ad).IsUnique();
    }
}
