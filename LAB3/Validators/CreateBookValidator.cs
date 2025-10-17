using FluentValidation;

namespace LAB3.Validators;

public class CreateBookValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookValidator()
    {
        RuleFor(x => x.Author).NotEmpty().MinimumLength(3).WithMessage("Author must be at least 3 characters long");
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).WithMessage("Title must be at least 3 characters long");
        RuleFor(x => x.Year).NotEmpty().ExclusiveBetween(-2000,2025).WithMessage("Year must be between -2000 and 2025");
    }
}