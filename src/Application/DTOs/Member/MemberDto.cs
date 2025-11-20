using System;

namespace Application.DTOs.Member;

/// <summary>
/// DTO для читання даних про члена бібліотеки
/// </summary>
public class MemberDto
{
    public int Id { get; set; }
    
    /// <summary>
    /// Повне ім'я (FirstName + LastName)
    /// </summary>
    public string FullName { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public string PhoneNumber { get; set; } = string.Empty;
    
    public DateTime MembershipDate { get; set; }
    
    public bool IsActive { get; set; }
}
