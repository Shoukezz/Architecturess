using System.Threading;
using System.Threading.Tasks;
using Application.Common.Events;
using Application.Common.Interfaces;
using Domain.Events;

namespace Application.EventHandlers;

public class BookReturnedEventHandler : IDomainEventHandler<BookReturnedEvent>
{
    private readonly INotificationService _notifications;

    public BookReturnedEventHandler(INotificationService notifications)
    {
        _notifications = notifications;
    }

    public Task HandleAsync(BookReturnedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var subj = "Book returned";
        var status = domainEvent.WasOverdue ? "overdue" : "on time";
        var msg = $"BookId={domainEvent.BookId} returned by MemberId={domainEvent.MemberId} on {domainEvent.ReturnDate:d} ({status}).";
        return _notifications.SendAsync(subj, msg, cancellationToken);
    }
}
