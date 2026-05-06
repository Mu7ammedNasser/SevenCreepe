using FluentValidation;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Validators
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
          
            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("English Name is required")
                .MaximumLength(100).WithMessage("English Name cannot exceed 100 characters");

            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("Arabic Name is required")
                .MaximumLength(100).WithMessage("Arabic Name cannot exceed 100 characters");
        }
    }
}
