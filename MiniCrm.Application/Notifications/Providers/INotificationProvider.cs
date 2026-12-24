using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Application.Notifications.Providers
{
    public interface INotificationProvider
    {
        ChannelType Channel { get; }
        string Name { get; }

        Task<ProviderResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken);
    }
}
