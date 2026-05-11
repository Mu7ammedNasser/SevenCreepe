using FluentValidation;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Validators
{
    public class AddToCartRequestValidator : AbstractValidator<AddToCartRequest>
    {
        public AddToCartRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Product ID is required.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

            RuleFor(x => x.VariantId)
                .GreaterThan(0).When(x => x.VariantId.HasValue)
                .WithMessage("Variant ID must be greater than 0.");

            RuleForEach(x => x.ExtraIds)
                .GreaterThan(0).When(x => x.ExtraIds != null)
                .WithMessage("Extra ID must be greater than 0.");
        }
    }
}
