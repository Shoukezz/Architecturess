using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces;

/// <summary>
/// Інтерфейс репозиторію для роботи з членами бібліотеки
/// Успадковує базові CRUD операції з IRepository
/// </summary>
public interface IMemberRepository : IRepository<Member>
{
    /// <summary>
    /// Отримати члена за email
    /// </summary>
    Task<Member?> GetByEmailAsync(string email);

    /// <summary>
    /// Отримати активних членів
    /// </summary>
    Task<IEnumerable<Member>> GetActiveMembersAsync();
}
