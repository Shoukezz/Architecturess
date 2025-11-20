using System;
using Application.DTOs.Loan;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Валідатор для CreateLoanDto
/// </summary>
public class CreateLoanDtoValidator : AbstractValidator<CreateLoanDto>
{
    public CreateLoanDtoValidator()
    {
        RuleFor(x => x.BookId)
            .GreaterThan(0)
            .WithMessage("ID книги має бути більше 0");

        RuleFor(x => x.MemberId)
            .GreaterThan(0)
            .WithMessage("ID члена має бути більше 0");

        RuleFor(x => x.DurationInDays)
            .GreaterThan(0)
            .WithMessage("Тривалість позики має бути більше 0 днів")
            .LessThanOrEqualTo(90)
            .WithMessage("Максимальна тривалість позики - 90 днів");
    }
}
