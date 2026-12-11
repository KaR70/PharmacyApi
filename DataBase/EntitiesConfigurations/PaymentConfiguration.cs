using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyApi.Entities;

namespace PharmacyApi.DataBase.EntitiesConfigurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(x => x.TotalPrice)
            .HasPrecision(18,2)
            .IsRequired();

        builder.Property(x => x.PaidAmount)
            .HasPrecision(18,2)
            .IsRequired();

        builder.Property(x => x.PurchaseDate)
            .IsRequired();

        builder.Property(x => x.DueDate)
            .IsRequired();

        builder.Property(x => x.Supplier)
            .HasMaxLength(150);

        builder.HasMany(x => x.Transactions)
            .WithOne(t => t.Payment)
            .HasForeignKey(t => t.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        // builder.Property(p => p.RemainingPayment)
        //     .HasColumnType("decimal(18,2)")
        //     .HasComputedColumnSql("[TotalPrice] - [PaidAmount]", stored: true);
    }
}