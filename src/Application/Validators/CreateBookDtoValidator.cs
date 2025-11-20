using System;
using System.Linq;
using Application.DTOs.Book;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Валідатор для CreateBookDto
/// </summary>
public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Назва книги є обов'язковою")
            .MaximumLength(200)
            .WithMessage("Назва книги не може перевищувати 200 символів");

        RuleFor(x => x.ISBN)
            .NotEmpty()
            .WithMessage("ISBN є обов'язковим")
            .Matches(@"^\d{10}(\d{3})?$")
            .WithMessage("ISBN має містити 10 або 13 цифр")
            .Must(BeValidISBN)
            .WithMessage("Невалідний формат ISBN");

        RuleFor(x => x.PublishedYear)
            .NotEmpty()
            .WithMessage("Рік публікації є обов'язковим")
            .InclusiveBetween(1000, DateTime.Now.Year)
            .WithMessage($"Рік публікації має бути між 1000 та {DateTime.Now.Year}");

        RuleFor(x => x.Genre)
            .NotEmpty()
            .WithMessage("Жанр є обов'язковим")
            .MaximumLength(100)
            .WithMessage("Жанр не може перевищувати 100 символів");

        RuleFor(x => x.TotalCopies)
            .GreaterThan(0)
            .WithMessage("Кількість примірників має бути більше 0")
            .LessThanOrEqualTo(10000)
            .WithMessage("Кількість примірників не може перевищувати 10000");

        RuleFor(x => x.AuthorId)
            .GreaterThan(0)
            .WithMessage("ID автора має бути більше 0");
    }

    /// <summary>
    /// Перевірка валідності ISBN (базова перевірка контрольної суми)
    /// </summary>
    private bool BeValidISBN(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        // Видаляємо всі нецифрові символи
        isbn = new string(isbn.Where(char.IsDigit).ToArray());

        if (isbn.Length == 10)
            return ValidateISBN10(isbn);
        
        if (isbn.Length == 13)
            return ValidateISBN13(isbn);

        return false;
    }

    /// <summary>
    /// Валідація ISBN-10
    /// </summary>
    private bool ValidateISBN10(string isbn)
    {
        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            sum += (isbn[i] - '0') * (10 - i);
        }
        
        int checkDigit = isbn[9] == 'X' ? 10 : (isbn[9] - '0');
        sum += checkDigit;

        return sum % 11 == 0;
    }

    /// <summary>
    /// Валідація ISBN-13
    /// </summary>
    private bool ValidateISBN13(string isbn)
    {
        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = isbn[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }

        int checkDigit = isbn[12] - '0';
        int calculatedCheck = (10 - (sum % 10)) % 10;

        return checkDigit == calculatedCheck;
    }
}
