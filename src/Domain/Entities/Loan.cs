using System;
using Domain.Common;
using Domain.Events;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Loan : Entity
{
    public int BookId { get; private set; }
    public int MemberId { get; private set; }
    public LoanPeriod Period { get; private set; } = null!;
    public DateTime? ReturnDate { get; private set; }
    public bool IsReturned { get; private set; }
    
    public Book Book { get; private set; } = null!;
    public Member Member { get; private set; } = null!;

    private Loan() { } // For EF Core

    public static Loan Create(Book book, Member member, int loanDurationInDays = 14)
    {
        if (book == null)
            throw new ArgumentNullException(nameof(book));
        
        if (member == null)
            throw new ArgumentNullException(nameof(member));

        if (!book.CanBeLoanedOut())
            throw new InvalidOperationException("Book is not available for loan");

        if (!member.CanBorrowMoreBooks())
            throw new InvalidOperationException("Member cannot borrow more books");

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            Period = LoanPeriod.Create(DateTime.Now, loanDurationInDays),
            IsReturned = false
        };

        book.LoanOut();
        
        loan.AddDomainEvent(new BookLoanedEvent(
            book.Id, 
            member.Id, 
            loan.Period.StartDate, 
            loan.Period.EndDate));

        return loan;
    }

    public void Return()
    {
        if (IsReturned)
            throw new InvalidOperationException("Book is already returned");

        ReturnDate = DateTime.Now;
        IsReturned = true;

        Book.ReturnCopy();

        var wasOverdue = Period.IsOverdue(ReturnDate.Value);
        AddDomainEvent(new BookReturnedEvent(BookId, MemberId, ReturnDate.Value, wasOverdue));
    }

    public bool IsOverdue()
    {
        if (IsReturned)
            return false;

        return Period.IsOverdue(DateTime.Now);
    }

    public int DaysOverdue()
    {
        if (!IsOverdue())
            return 0;

        return Period.DaysOverdue(DateTime.Now);
    }

    public decimal CalculateFine(decimal finePerDay = 5m)
    {
        var daysOverdue = DaysOverdue();
        return daysOverdue * finePerDay;
    }
}
