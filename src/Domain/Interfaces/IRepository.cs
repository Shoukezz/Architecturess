using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces;

/// <summary>
/// Базовий generic інтерфейс репозиторію для всіх сутностей
/// </summary>
/// <typeparam name="T">Тип сутності</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Отримати сутність за ID
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Отримати всі сутності
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Додати нову сутність
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Оновити існуючу сутність
    /// </summary>
    Task UpdateAsync(T entity);

    /// <summary>
    /// Видалити сутність за ID
    /// </summary>
    Task DeleteAsync(int id);
}
