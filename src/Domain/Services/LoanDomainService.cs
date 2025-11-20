using System;
using Domain.Entities;

namespace Domain.Services;

public class LoanDomainService
{
    public Loan CreateLoan(Book book, Member member, int durationInDays = 14)
    {
        ValidateLoanCreation(book, member);
        return Loan.Create(book, member, durationInDays);
    }

    public void ReturnBook(Loan loan)
    {
        if (loan == null)
            throw new ArgumentNullException(nameof(loan));

        loan.Return();
    }

    public decimal CalculateTotalFines(Member member, decimal finePerDay = 5m)
    {
        if (member == null)
            throw new ArgumentNullException(nameof(member));

        decimal totalFines = 0;
        foreach (var loan in member.Loans)
        {
            if (!loan.IsReturned && loan.IsOverdue())
            {
                totalFines += loan.CalculateFine(finePerDay);
            }
        }

        return totalFines;
    }

    private void ValidateLoanCreation(Book book, Member member)
    {
        if (book == null)
            throw new ArgumentNullException(nameof(book));

        if (member == null)
            throw new ArgumentNullException(nameof(member));

        if (!member.IsActive)
            throw new InvalidOperationException("Member account is not active");

        if (!book.CanBeLoanedOut())
            throw new InvalidOperationException($"Book '{book.Title}' is not available");

        if (!member.CanBorrowMoreBooks())
            throw new InvalidOperationException($"Member '{member.Name.FullName}' has reached the maximum loan limit");
    }
}
