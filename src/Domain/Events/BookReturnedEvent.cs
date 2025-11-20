using System;

namespace Domain.Events;

public class BookReturnedEvent : IDomainEvent
{
    public int BookId { get; }
    public int MemberId { get; }
    public DateTime ReturnDate { get; }
    public bool WasOverdue { get; }
    public DateTime OccurredOn { get; }

    public BookReturnedEvent(int bookId, int memberId, DateTime returnDate, bool wasOverdue)
    {
        BookId = bookId;
        MemberId = memberId;
        ReturnDate = returnDate;
        WasOverdue = wasOverdue;
        OccurredOn = DateTime.UtcNow;
    }
}
