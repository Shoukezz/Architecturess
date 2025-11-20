using Application.DTOs.Member;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Валідатор для CreateMemberDto
/// </summary>
public class CreateMemberDtoValidator : AbstractValidator<CreateMemberDto>
{
    public CreateMemberDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Ім'я є обов'язковим")
            .MaximumLength(50)
            .WithMessage("Ім'я не може перевищувати 50 символів");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Прізвище є обов'язковим")
            .MaximumLength(50)
            .WithMessage("Прізвище не може перевищувати 50 символів");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email є обов'язковим")
            .EmailAddress()
            .WithMessage("Невалідний формат email")
            .MaximumLength(100)
            .WithMessage("Email не може перевищувати 100 символів");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Номер телефону є обов'язковим")
            .Matches(@"^\+?[1-9]\d{1,14}$")
            .WithMessage("Невалідний формат номеру телефону. Використовуйте міжнародний формат (наприклад, +380501234567)");
    }
}
