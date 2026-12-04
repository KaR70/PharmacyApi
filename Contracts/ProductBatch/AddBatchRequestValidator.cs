using System.Data;
using FluentValidation;

namespace PharmacyApi.Contracts.ProductBatch;

public class AddBatchRequestValidator : AbstractValidator<AddBatchRequest>
{
    public AddBatchRequestValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0);
        
        RuleFor(x => x.ExpireDate)
            .GreaterThan(DateOnly.FromDateTime(DateTime.Today));

        RuleFor(x => x.ProductionDate)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .When(x => x.ProductionDate.HasValue);

        RuleFor(x => x.ProductId)
            .GreaterThan(0);
    }
}