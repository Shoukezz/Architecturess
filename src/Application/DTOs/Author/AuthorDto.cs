using System;

namespace Application.DTOs.Author;

/// <summary>
/// DTO для читання даних про автора
/// </summary>
public class AuthorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Biography { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public int Age { get; set; }
    public int BooksCount { get; set; }
}
