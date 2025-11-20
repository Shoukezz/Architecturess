using System;
using Application.DTOs.Author;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Валідатор для CreateAuthorDto
/// </summary>
public class CreateAuthorDtoValidator : AbstractValidator<CreateAuthorDto>
{
    public CreateAuthorDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Ім'я автора є обов'язковим")
            .MaximumLength(50)
            .WithMessage("Ім'я не може перевищувати 50 символів");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Прізвище автора є обов'язковим")
            .MaximumLength(50)
            .WithMessage("Прізвище не може перевищувати 50 символів");

        RuleFor(x => x.Biography)
            .MaximumLength(2000)
            .WithMessage("Біографія не може перевищувати 2000 символів")
            .When(x => !string.IsNullOrEmpty(x.Biography));

        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .WithMessage("Дата народження є обов'язковою")
            .LessThan(DateTime.Now)
            .WithMessage("Дата народження не може бути в майбутньому")
            .GreaterThan(new DateTime(1800, 1, 1))
            .WithMessage("Дата народження має бути після 1800 року");
    }
}
