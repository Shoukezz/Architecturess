using System.Threading;
using System.Threading.Tasks;
using Domain.Interfaces;
using Infrastructure.Repositories;

namespace Infrastructure.Data;

/// <summary>
/// Реалізація патерну Unit of Work для координації репозиторіїв
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryContext _context;
    private IBookRepository? _books;
    private IMemberRepository? _members;
    private ILoanRepository? _loans;
    private IAuthorRepository? _authors;

    public UnitOfWork(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Репозиторій книг (lazy initialization)
    /// </summary>
    public IBookRepository Books
    {
        get
        {
            _books ??= new BookRepository(_context);
            return _books;
        }
    }

    /// <summary>
    /// Репозиторій членів (lazy initialization)
    /// </summary>
    public IMemberRepository Members
    {
        get
        {
            _members ??= new MemberRepository(_context);
            return _members;
        }
    }

    /// <summary>
    /// Репозиторій позик (lazy initialization)
    /// </summary>
    public ILoanRepository Loans
    {
        get
        {
            _loans ??= new LoanRepository(_context);
            return _loans;
        }
    }

    /// <summary>
    /// Репозиторій авторів (lazy initialization)
    /// </summary>
    public IAuthorRepository Authors
    {
        get
        {
            _authors ??= new AuthorRepository(_context);
            return _authors;
        }
    }

    /// <summary>
    /// Зберегти всі зміни в базі даних
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Звільнити ресурси
    /// </summary>
    public void Dispose()
    {
        _context.Dispose();
    }
}
