using Koko.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koko.Web.Data.Configurations;

public class KlinikCalismaSaatiConfiguration : IEntityTypeConfiguration<KlinikCalismaSaati>
{
    public void Configure(EntityTypeBuilder<KlinikCalismaSaati> builder)
    {
        builder.HasKey(x => x.Id);

        // Only one working-hours row per DayOfWeek.
        builder.HasIndex(x => x.Gun).IsUnique();
    }
}
