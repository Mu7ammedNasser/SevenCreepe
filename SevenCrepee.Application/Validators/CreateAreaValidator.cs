using FluentValidation;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Validators
{
    public class CreateAreaValidator : AbstractValidator<CreateAreaDto>
    {
        public CreateAreaValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Area name is required.")
                .MaximumLength(200).WithMessage("Area name cannot exceed 200 characters.");

            RuleFor(x => x.ShippingPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Shipping price must be zero or positive.");
        }
    }
}
