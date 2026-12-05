using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class KlinikBilgiConfiguration : IEntityTypeConfiguration<KlinikBilgi>
{
    public void Configure(EntityTypeBuilder<KlinikBilgi> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Ad).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Adres).IsRequired().HasMaxLength(500);
        builder.Property(x => x.Telefon).IsRequired().HasMaxLength(20);
        builder.Property(x => x.AcilTelefon).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Eposta).IsRequired().HasMaxLength(150);
        builder.Property(x => x.HakkimizdaMetni).IsRequired().HasMaxLength(4000);
    }
}
