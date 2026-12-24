using MiniCrm.Application.Notifications.Channels;

namespace MiniCrm.Application.Storage
{
    public interface INotificationRepository
    {
        Task SaveAsync(NotificationResult result, CancellationToken ct);

        Task<List<NotificationResult>> GetByContactAsync(Guid contactId, CancellationToken ct);

        // Every saved result, for the metrics page.
        Task<List<NotificationResult>> GetAllAsync(CancellationToken ct);
    }
}
