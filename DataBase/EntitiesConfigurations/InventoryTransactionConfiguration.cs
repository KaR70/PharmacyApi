using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyApi.Entities;

namespace PharmacyApi.DataBase.EntitiesConfigurations;

public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
    {
        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.Property(x => x.Type)
            .IsRequired();

        builder.HasOne(x => x.Product)
            .WithMany(p => p.InventoryTransactions)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ProductBatch)
            .WithMany(pb => pb.InventoryTransactions)
            .HasForeignKey(x => x.ProductBatchId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AdjustmentReason)
            .WithMany(a => a.InventoryTransactions)
            .HasForeignKey(x => x.AdjustmentReasonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}