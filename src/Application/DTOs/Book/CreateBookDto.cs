using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Book;

/// <summary>
/// DTO для створення нової книги
/// </summary>
public class CreateBookDto
{
    [Required(ErrorMessage = "Назва книги є обов'язковою")]
    [StringLength(200, ErrorMessage = "Назва не може перевищувати 200 символів")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN є обов'язковим")]
    [RegularExpression(@"^\d{3}-\d{1,5}-\d{1,7}-\d{1,7}-\d{1}$|^\d{10}$|^\d{13}$", ErrorMessage = "Некоректний формат ISBN")]
    public string ISBN { get; set; } = string.Empty;

    [Range(1000, 9999, ErrorMessage = "Рік публікації має бути між 1000 та 9999")]
    public int PublishedYear { get; set; }

    [Required(ErrorMessage = "Жанр є обов'язковим")]
    [StringLength(100, ErrorMessage = "Жанр не може перевищувати 100 символів")]
    public string Genre { get; set; } = string.Empty;

    [Range(1, 10000, ErrorMessage = "Кількість примірників має бути від 1 до 10000")]
    public int TotalCopies { get; set; }

    [Required(ErrorMessage = "ID автора є обов'язковим")]
    public int AuthorId { get; set; }
}
