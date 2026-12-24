using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Infrastructure.Notifications.Channels
{
    public class WebhookNotificationChannel : INotificationChannel
    {
        public ChannelType Channel => ChannelType.Webhook;

        private readonly INotificationProviderFactory _factory;

        public WebhookNotificationChannel(INotificationProviderFactory factory)
        {
            _factory = factory;
        }

        public async Task<NotificationResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken)
        {
            var provider = _factory.Resolve(Channel);
            var providerResult = await provider.SendAsync(notificationMessage, cancellationToken);

            return new NotificationResult(
                notificationMessage.ContactId,
                Channel,
                providerResult.Success ? NotificationStatus.Succeeded : NotificationStatus.Failed,
                provider.Name,
                providerResult.Error,
                DateTime.UtcNow);
        }
    }
}
