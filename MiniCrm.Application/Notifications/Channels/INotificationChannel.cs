using MiniCrm.Domain.Enums;

namespace MiniCrm.Application.Notifications.Channels
{
    public interface INotificationChannel
    {
        ChannelType Channel { get; }

        Task<NotificationResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken);
    }
}
