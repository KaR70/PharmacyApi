using FluentValidation;

namespace PharmacyApi.Contracts.ProductType;

public class ProductTypeRequestValidator : AbstractValidator<ProductTypeRequest>
{
    public ProductTypeRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}