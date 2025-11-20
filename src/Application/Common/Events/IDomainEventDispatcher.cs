using System.Threading;
using System.Threading.Tasks;
using Domain.Events;

namespace Application.Common.Events;

public interface IDomainEventDispatcher
{
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}
