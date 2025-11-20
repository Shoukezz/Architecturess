using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Events;
using Domain.Events;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Events;

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public DomainEventDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var handlerInterface = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
        var handlers = _serviceProvider.GetServices(handlerInterface) ?? Array.Empty<object>();

        foreach (var handler in handlers)
        {
            var method = handlerInterface.GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.Instance);
            if (method is null) continue;

            var task = method.Invoke(handler, new object?[] { domainEvent, cancellationToken }) as Task;
            if (task is not null) await task.ConfigureAwait(false);
        }
    }
}
