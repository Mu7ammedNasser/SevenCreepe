using FluentValidation;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Validators
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator()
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

            RuleFor(x => x.BasePrice)
                .GreaterThanOrEqualTo(0).WithMessage("Base Price must be zero or positive");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Category ID is required");
        }
    }
}
