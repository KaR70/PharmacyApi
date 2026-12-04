using Mapster;
using PharmacyApi.Contracts.Inventory;
using PharmacyApi.Contracts.Product;
using PharmacyApi.Contracts.ProductType;
using PharmacyApi.Entities;
using PharmacyApi.Enums;

namespace PharmacyApi.Mapping;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product, ProductResponse>()
            .Map(dest => dest.Company, src => src.Company.Name)
            .Map(dest => dest.ProductType, src => src.ProductType.Name)
            .Map(dest => dest.UnitOfMeasurement, src => src.UnitOfMeasurement.Name)
            .Map(dest => dest.BatchId, src => src.Batches
                .OrderByDescending(x => x.Id)
                .Select(x => x.Id)
                .FirstOrDefault())
            .Map(dest => dest.ExpireDate, src => src.Batches
                .OrderByDescending(x => x.Id)
                .Select(x => x.ExpireDate)
                .FirstOrDefault());

        config.NewConfig<AdjustStockRequest, InventoryTransaction>()
            .Map(dest => dest.AdjustmentReasonId, src => src.ReasonId)
            .Map(dest => dest.Quantity, src => src.AmountToBeAdjusted)
            .Map(dest => dest.Type, src => InventoryTransactionType.Adjustment);

        config.NewConfig<ProductType, ProductTypeResponse>()
            .Map(dest => dest.Count, src => src.Products.Count);

        
    }
}