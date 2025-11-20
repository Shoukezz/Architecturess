using System;
using Application.DTOs.Book;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Валідатор для UpdateBookDto
/// </summary>
public class UpdateBookDtoValidator : AbstractValidator<UpdateBookDto>
{
    public UpdateBookDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID книги має бути більше 0");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Назва книги є обов'язковою")
            .MaximumLength(200)
            .WithMessage("Назва книги не може перевищувати 200 символів");

        RuleFor(x => x.Genre)
            .NotEmpty()
            .WithMessage("Жанр є обов'язковим")
            .MaximumLength(100)
            .WithMessage("Жанр не може перевищувати 100 символів");
    }
}
