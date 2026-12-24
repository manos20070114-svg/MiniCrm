using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Infrastructure.Notifications.Channels
{
    public class ViberNotificationChannel : INotificationChannel
    {
        public ChannelType Channel => ChannelType.Viber;

        private readonly INotificationProviderFactory _factory;

        public ViberNotificationChannel(INotificationProviderFactory factory)
        {
            _factory = factory;
        }

        public async Task<NotificationResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(notificationMessage.PhoneNumber))
            {
                return new NotificationResult(
                    notificationMessage.ContactId,
                    Channel,
                    NotificationStatus.Failed,
                    "None",
                    "Contact has no phone number",
                    DateTime.UtcNow);
            }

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
