using System.Reflection;
using Microsoft.EntityFrameworkCore;
using PharmacyApi.Entities;

namespace PharmacyApi.DataBase;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductType> ProductTypes { get; set; }
    public DbSet<UnitOfMeasurement> UnitOfMeasurements { get; set; }
    public DbSet<AdjustmentReason> AdjustmentReasons { get; set; }
    public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
    public DbSet<ProductBatch> ProductBatches { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        base.OnModelCreating(modelBuilder);
    }

    // TODO: Do tthis when adding the user and claim logic
    // public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    // {
    //     var entries = ChangeTracker.Entries<AuditableEntity>();

    //     foreach (var entityEntry in entries)
    //     {
    //         var currentUserId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

    //         if (entityEntry.State == EntityState.Added)
    //         {
    //             entityEntry.Property(x => x.CreatedById).CurrentValue = currentUserId!;
    //         }
    //         else if (entityEntry.State == EntityState.Modified)
    //         {
    //             entityEntry.Property(x => x.UpdatedById).CurrentValue = currentUserId;
    //             entityEntry.Property(x => x.UpdatedOn).CurrentValue = DateTime.UtcNow;
    //         }
    //     }

    //     return base.SaveChangesAsync(cancellationToken);
    // }
}