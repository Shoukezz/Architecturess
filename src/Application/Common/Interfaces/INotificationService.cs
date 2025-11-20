using System.Threading;
using System.Threading.Tasks;

namespace Application.Common.Interfaces;

public interface INotificationService
{
    Task SendAsync(string subject, string message, CancellationToken cancellationToken = default);
}
