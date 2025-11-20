using System;

namespace Domain.Events;

public class BookLoanedEvent : IDomainEvent
{
    public int BookId { get; }
    public int MemberId { get; }
    public DateTime LoanDate { get; }
    public DateTime DueDate { get; }
    public DateTime OccurredOn { get; }

    public BookLoanedEvent(int bookId, int memberId, DateTime loanDate, DateTime dueDate)
    {
        BookId = bookId;
        MemberId = memberId;
        LoanDate = loanDate;
        DueDate = dueDate;
        OccurredOn = DateTime.UtcNow;
    }
}
