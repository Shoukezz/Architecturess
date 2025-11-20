using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Events;
using Application.Common.Interfaces;
using Domain.Events;

namespace Application.EventHandlers;

public class BookLoanedEventHandler : IDomainEventHandler<BookLoanedEvent>
{
    private readonly INotificationService _notifications;

    public BookLoanedEventHandler(INotificationService notifications)
    {
        _notifications = notifications;
    }

    public Task HandleAsync(BookLoanedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var subj = "Book loaned";
        var msg = $"BookId={domainEvent.BookId} loaned to MemberId={domainEvent.MemberId}. Due: {domainEvent.DueDate.ToString("d", CultureInfo.InvariantCulture)}.";
        return _notifications.SendAsync(subj, msg, cancellationToken);
    }
}
