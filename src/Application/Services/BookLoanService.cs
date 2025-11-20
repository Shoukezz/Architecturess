using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

/// <summary>
/// Сервіс для управління позиками книг
/// Демонструє використання Unit of Work для транзакційних операцій
/// </summary>
public class BookLoanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICustomLogger _logger;

    public BookLoanService(IUnitOfWork unitOfWork, ICustomLogger logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Видати книгу користувачу
    /// Демонструє транзакційність через Unit of Work
    /// </summary>
    public async Task<Loan> LoanOutAsync(int bookId, int memberId, DateTime dueDate)
    {
        _logger.Log($"Початок процесу видачі книги. BookId: {bookId}, MemberId: {memberId}");

        // 1. Перевірка існування книги
        var book = await _unitOfWork.Books.GetByIdAsync(bookId);
        if (book == null)
        {
            _logger.Log($"Помилка: Книга з ID {bookId} не знайдена");
            throw new InvalidOperationException($"Книга з ID {bookId} не знайдена");
        }

        // 2. Перевірка доступності книги
        if (book.AvailableCopies <= 0)
        {
            _logger.Log($"Помилка: Книга '{book.Title}' недоступна для видачі");
            throw new InvalidOperationException($"Книга '{book.Title}' недоступна для видачі");
        }

        // 3. Перевірка існування члена бібліотеки
        var member = await _unitOfWork.Members.GetByIdAsync(memberId);
        if (member == null)
        {
            _logger.Log($"Помилка: Член бібліотеки з ID {memberId} не знайдений");
            throw new InvalidOperationException($"Член бібліотеки з ID {memberId} не знайдений");
        }

        // 4. Перевірка активності члена
        if (!member.IsActive)
        {
            _logger.Log($"Помилка: Член бібліотеки {member.Name.FirstName} {member.Name.LastName} неактивний");
            throw new InvalidOperationException($"Член бібліотеки неактивний");
        }

        // 5. Створення запису про позику (автоматично зменшує кількість доступних книг)
        var loanDurationInDays = (dueDate - DateTime.UtcNow).Days;
        if (loanDurationInDays <= 0) loanDurationInDays = 14; // За замовчуванням 14 днів
        
        var loan = Loan.Create(book, member, loanDurationInDays);
        _logger.Log($"Кількість доступних примірників книги '{book.Title}' зменшена до {book.AvailableCopies}");

        await _unitOfWork.Loans.AddAsync(loan);
        _logger.Log($"Створено запис про позику з DueDate: {dueDate:yyyy-MM-dd}");

        // 7. ВАЖЛИВО: Збереження всіх змін як одна транзакція
        // Якщо будь-яка операція не вдасться, всі зміни будуть відкочені
        var savedRecords = await _unitOfWork.SaveChangesAsync();
        _logger.Log($"Транзакція завершена успішно. Збережено записів: {savedRecords}");

        return loan;
    }

    /// <summary>
    /// Повернути книгу
    /// </summary>
    public async Task<Loan> ReturnBookAsync(int loanId)
    {
        _logger.Log($"Початок процесу повернення книги. LoanId: {loanId}");

        // 1. Отримання інформації про позику
        var loan = await _unitOfWork.Loans.GetByIdAsync(loanId);
        if (loan == null)
        {
            _logger.Log($"Помилка: Позика з ID {loanId} не знайдена");
            throw new InvalidOperationException($"Позика з ID {loanId} не знайдена");
        }

        // 2. Перевірка, чи книга вже повернена
        if (loan.IsReturned)
        {
            _logger.Log($"Помилка: Книга за позикою {loanId} вже була повернена");
            throw new InvalidOperationException("Книга вже була повернена");
        }

        // 3. Отримання інформації про книгу
        var book = await _unitOfWork.Books.GetByIdAsync(loan.BookId);
        if (book == null)
        {
            _logger.Log($"Помилка: Книга з ID {loan.BookId} не знайдена");
            throw new InvalidOperationException($"Книга з ID {loan.BookId} не знайдена");
        }

        // 4. Оновлення статусу позики (автоматично збільшує кількість доступних книг)
        loan.Return();
        await _unitOfWork.Loans.UpdateAsync(loan);
        _logger.Log($"Позику {loanId} помічено як повернену");
        _logger.Log($"Кількість доступних примірників книги '{book.Title}' збільшена до {book.AvailableCopies}");

        // 6. Збереження всіх змін як одна транзакція
        var savedRecords = await _unitOfWork.SaveChangesAsync();
        _logger.Log($"Транзакція повернення завершена успішно. Збережено записів: {savedRecords}");

        return loan;
    }

    /// <summary>
    /// Отримати активні позики члена бібліотеки
    /// </summary>
    public async Task<IEnumerable<Loan>> GetActiveLoansByMemberAsync(int memberId)
    {
        _logger.Log($"Отримання активних позик для члена {memberId}");
        
        var member = await _unitOfWork.Members.GetByIdAsync(memberId);
        if (member == null)
        {
            throw new InvalidOperationException($"Член бібліотеки з ID {memberId} не знайдений");
        }

        var allLoans = await _unitOfWork.Loans.GetAllAsync();
        var activeLoans = new List<Loan>();
        
        foreach (var loan in allLoans)
        {
            if (loan.MemberId == memberId && !loan.IsReturned)
            {
                activeLoans.Add(loan);
            }
        }
        
        return activeLoans;
    }

    /// <summary>
    /// Отримати прострочені позики
    /// </summary>
    public async Task<IEnumerable<Loan>> GetOverdueLoansAsync()
    {
        _logger.Log("Отримання списку прострочених позик");
        
        var allLoans = await _unitOfWork.Loans.GetAllAsync();
        var overdueLoans = new List<Loan>();
        var now = DateTime.UtcNow;
        
        foreach (var loan in allLoans)
        {
            if (!loan.IsReturned && loan.Period.EndDate < now)
            {
                overdueLoans.Add(loan);
            }
        }
        
        return overdueLoans;
    }
}
