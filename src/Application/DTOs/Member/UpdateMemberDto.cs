using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Member;

/// <summary>
/// DTO для оновлення даних члена бібліотеки
/// </summary>
public class UpdateMemberDto
{
    [Required]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Ім'я є обов'язковим")]
    [StringLength(50, ErrorMessage = "Ім'я не може перевищувати 50 символів")]
    public string FirstName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Прізвище є обов'язковим")]
    [StringLength(50, ErrorMessage = "Прізвище не може перевищувати 50 символів")]
    public string LastName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Email є обов'язковим")]
    [EmailAddress(ErrorMessage = "Некоректний формат email")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Номер телефону є обов'язковим")]
    [Phone(ErrorMessage = "Некоректний формат номеру телефону")]
    public string PhoneNumber { get; set; } = string.Empty;
    
    public bool IsActive { get; set; }
}
