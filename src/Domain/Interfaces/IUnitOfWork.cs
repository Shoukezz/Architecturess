using System;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Interfaces;

/// <summary>
/// Інтерфейс Unit of Work для координації роботи репозиторіїв
/// та забезпечення транзакційності операцій
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Репозиторій для роботи з книгами
    /// </summary>
    IBookRepository Books { get; }

    /// <summary>
    /// Репозиторій для роботи з членами бібліотеки
    /// </summary>
    IMemberRepository Members { get; }

    /// <summary>
    /// Репозиторій для роботи з позиками
    /// </summary>
    ILoanRepository Loans { get; }

    /// <summary>
    /// Репозиторій для роботи з авторами
    /// </summary>
    IAuthorRepository Authors { get; }

    /// <summary>
    /// Зберегти всі зміни в базі даних як одну транзакцію
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Кількість збережених записів</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
