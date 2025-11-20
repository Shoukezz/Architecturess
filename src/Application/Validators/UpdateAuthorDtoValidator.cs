using System;
using Application.DTOs.Author;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Валідатор для UpdateAuthorDto
/// </summary>
public class UpdateAuthorDtoValidator : AbstractValidator<UpdateAuthorDto>
{
    public UpdateAuthorDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID автора має бути більше 0");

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
    }
}
