using System.Threading;
using System.Threading.Tasks;
using Domain.Events;

namespace Application.Common.Events;

public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default);
}
