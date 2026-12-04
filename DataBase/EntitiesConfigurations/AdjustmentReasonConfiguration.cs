using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyApi.Entities;

namespace PharmacyApi.DataBase.EntitiesConfigurations;

public class AdjustmentReasonConfiguration : IEntityTypeConfiguration<AdjustmentReason>
{
    public void Configure(EntityTypeBuilder<AdjustmentReason> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasData(
            new AdjustmentReason {Id = 1, Name = "تلف"},
            new AdjustmentReason {Id = 2, Name = "فقد/سرقه"},
            new AdjustmentReason {Id = 3, Name = "تصحيح بعد الجرد"},
            new AdjustmentReason {Id = 4, Name = "اخري"}
        );
    }
}