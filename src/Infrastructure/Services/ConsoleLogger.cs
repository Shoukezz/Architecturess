using Application.Interfaces;
using System;

namespace Infrastructure.Services;

public class ConsoleLogger : ICustomLogger
{
    private readonly Guid _instanceId;

    public ConsoleLogger()
    {
        _instanceId = Guid.NewGuid();
        Console.WriteLine($"[ConsoleLogger] Створено новий екземпляр: {_instanceId}");
    }

    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [Instance: {_instanceId}] {message}");
    }
}
