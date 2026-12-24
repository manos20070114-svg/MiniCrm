using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Infrastructure.Notifications.Channels
{
    public class EmailNotificationChannel : INotificationChannel
    {
        // (1) Identity: this channel always answers "I am Email".
        public ChannelType Channel => ChannelType.Email;

        // (2) The channel does NOT send by itself. It asks the factory for a provider.
        private readonly INotificationProviderFactory _factory;

        public EmailNotificationChannel(INotificationProviderFactory factory)
        {
            _factory = factory;
        }

        // (3) async, because inside we really wait for the provider (network).
        public async Task<NotificationResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken)
        {
            // (4) Check the data THIS channel needs. Missing = expected outcome,
            //     so we return a Failed result instead of throwing.
            if (string.IsNullOrWhiteSpace(notificationMessage.Email))
            {
                return new NotificationResult(
                    notificationMessage.ContactId,
                    Channel,
                    NotificationStatus.Failed,
                    "None",
                    "Contact has no email address",
                    DateTime.UtcNow);
            }

            // (5) Ask the factory: "who delivers Email?" (appsettings decides: Smtp).
            var provider = _factory.Resolve(Channel);

            // (6) Let the provider deliver. It answers only: success yes/no + error.
            var providerResult = await provider.SendAsync(notificationMessage, cancellationToken);

            // (7) Wrap the small ProviderResult into the full NotificationResult.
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
