using FluentValidation;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Validators
{
    public class CreateAreaValidator : AbstractValidator<CreateAreaDto>
    {
        public CreateAreaValidator()
        {
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("Area Arabic name is required.")
                .MaximumLength(200).WithMessage("Area Arabic name cannot exceed 200 characters.");

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("Area English name is required.")
                .MaximumLength(200).WithMessage("Area English name cannot exceed 200 characters.");

            RuleFor(x => x.ShippingPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Shipping price must be zero or positive.");
        }
    }
}
