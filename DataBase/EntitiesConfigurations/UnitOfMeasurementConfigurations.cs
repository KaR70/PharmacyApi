using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyApi.Entities;

namespace PharmacyApi.DataBase.EntitiesConfigurations;

public class UnitOfMeasurementConfigurations : IEntityTypeConfiguration<UnitOfMeasurement>
{
    public void Configure(EntityTypeBuilder<UnitOfMeasurement> builder)
    {
        builder.HasQueryFilter(x => x.IsActive);

        builder.Property( x => x.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasMany(u => u.Products)
            .WithOne(p => p.UnitOfMeasurement)
            .HasForeignKey(p => p.UnitOfMeasurementId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}