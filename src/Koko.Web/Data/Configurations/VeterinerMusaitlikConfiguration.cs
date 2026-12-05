using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class VeterinerMusaitlikConfiguration : IEntityTypeConfiguration<VeterinerMusaitlik>
{
    public void Configure(EntityTypeBuilder<VeterinerMusaitlik> builder)
    {
        builder.HasKey(m => m.Id);

        builder.HasIndex(m => new { m.VeterinerId, m.Gun });

        builder.HasOne(m => m.Veteriner)
            .WithMany(v => v.Musaitlikler)
            .HasForeignKey(m => m.VeterinerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
