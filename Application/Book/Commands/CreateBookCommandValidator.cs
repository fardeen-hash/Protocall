using FluentValidation;

namespace Application.Books.Commands;

public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
{
    public CreateBookCommandValidator()
    {
        RuleFor(x => x.Title)
             .NotEmpty().WithMessage("Title is required")
             .Length(1, 200).WithMessage("Title must be between 1 and 200 characters");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("Author is required")
            .Length(1, 100).WithMessage("Author must be between 1 and 100 characters");

        RuleFor(x => x.Year)
            .GreaterThan(0).WithMessage("Year must be greater than 0")
            .LessThanOrEqualTo(DateTime.Now.Year + 10).WithMessage("Year cannot be more than 10 years in the future");
    }
}
