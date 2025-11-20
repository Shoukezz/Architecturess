using Application.DTOs.Member;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Валідатор для UpdateMemberDto
/// </summary>
public class UpdateMemberDtoValidator : AbstractValidator<UpdateMemberDto>
{
    public UpdateMemberDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID члена має бути більше 0");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Ім'я є обов'язковим")
            .MaximumLength(50)
            .WithMessage("Ім'я не може перевищувати 50 символів")
            .Matches(@"^[a-zA-Zа-яА-ЯіІїЇєЄґҐ\s'-]+$")
            .WithMessage("Ім'я може містити тільки літери, пробіли, дефіси та апострофи");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Прізвище є обов'язковим")
            .MaximumLength(50)
            .WithMessage("Прізвище не може перевищувати 50 символів")
            .Matches(@"^[a-zA-Zа-яА-ЯіІїЇєЄґҐ\s'-]+$")
            .WithMessage("Прізвище може містити тільки літери, пробіли, дефіси та апострофи");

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
            .WithMessage("Невалідний формат номеру телефону");
    }
}
