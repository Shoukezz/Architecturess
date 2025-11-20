using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;

namespace Infrastructure.Services;

public class ConsoleNotificationService : INotificationService
{
    public Task SendAsync(string subject, string message, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[NOTIFY] {subject} :: {message}");
        return Task.CompletedTask;
    }
}
