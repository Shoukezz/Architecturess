using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Book;

/// <summary>
/// DTO для оновлення книги
/// </summary>
public class UpdateBookDto
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва книги є обов'язковою")]
    [StringLength(200, ErrorMessage = "Назва не може перевищувати 200 символів")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Жанр є обов'язковим")]
    [StringLength(100, ErrorMessage = "Жанр не може перевищувати 100 символів")]
    public string Genre { get; set; } = string.Empty;
}
