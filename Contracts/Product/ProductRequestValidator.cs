using FluentValidation;

namespace PharmacyApi.Contracts.Product;

public class ProductRequestValidator : AbstractValidator<ProductRequest>
{
    public ProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(180);
        
        RuleFor(x => x.ScientificName)
            .NotEmpty()
            .MaximumLength(180);

        RuleFor(x => x.Barcode)
            .NotEmpty()
            .MaximumLength(95);

        RuleFor(x => x.Description)
            .MaximumLength(300);
        
        RuleFor(x => x.BuyingPrice)
            .GreaterThan(0);
        
        RuleFor(x => x.SellingPrice)
            .GreaterThan(0);

        RuleFor(x => x.CompanyId)
            .GreaterThan(0);
        
        RuleFor(x => x.ProductTypeId)
            .GreaterThan(0);

        RuleFor(x => x.UnitOfMeasurementId)
            .GreaterThan(0);

        //TODO: decide wether to add this or not
        // RuleFor(x => x.BatchNumber)
        //     .NotEmpty()
        //     .MaximumLength(180);

        RuleFor(x => x.ExpireDate)
            .GreaterThan(DateOnly.FromDateTime(DateTime.Today));
        
        RuleFor(x => x.ProductionDate)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .When(x => x.ProductionDate.HasValue);
    }
}