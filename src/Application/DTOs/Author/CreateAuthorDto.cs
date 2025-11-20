using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Author;

/// <summary>
/// DTO для створення нового автора
/// </summary>
public class CreateAuthorDto
{
    [Required(ErrorMessage = "Ім'я є обов'язковим")]
    [StringLength(50, ErrorMessage = "Ім'я не може перевищувати 50 символів")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Прізвище є обов'язковим")]
    [StringLength(50, ErrorMessage = "Прізвище не може перевищувати 50 символів")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Біографія не може перевищувати 2000 символів")]
    public string Biography { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дата народження є обов'язковою")]
    public DateTime BirthDate { get; set; }
}
