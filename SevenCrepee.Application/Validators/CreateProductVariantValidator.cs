using FluentValidation;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Validators
{
    public class CreateProductVariantValidator : AbstractValidator<CreateProductVariantDto>
    {
        public CreateProductVariantValidator()
        {
            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("English Name is required")
                .MaximumLength(200).WithMessage("English Name cannot exceed 200 characters");

            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("Arabic Name is required")
                .MaximumLength(200).WithMessage("Arabic Name cannot exceed 200 characters");

            RuleFor(x => x.DescriptionEn)
                .MaximumLength(2000).WithMessage("English Description cannot exceed 2000 characters")
                .When(x => !string.IsNullOrEmpty(x.DescriptionEn));

            RuleFor(x => x.DescriptionAr)
                .MaximumLength(2000).WithMessage("Arabic Description cannot exceed 2000 characters")
                .When(x => !string.IsNullOrEmpty(x.DescriptionAr));

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be zero or positive");

            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Product ID is required");
        }
    }
}
