using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Loan;

/// <summary>
/// DTO для створення нової позики
/// </summary>
public class CreateLoanDto
{
    [Required(ErrorMessage = "ID книги є обов'язковим")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "ID члена є обов'язковим")]
    public int MemberId { get; set; }

    [Range(1, 365, ErrorMessage = "Тривалість позики має бути від 1 до 365 днів")]
    public int DurationInDays { get; set; } = 14;
}
