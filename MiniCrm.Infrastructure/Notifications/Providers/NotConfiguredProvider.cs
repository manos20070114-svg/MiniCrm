using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Infrastructure.Notifications.Providers
{
    public class NotConfiguredProvider : INotificationProvider
    {

        private readonly ChannelType _channel;
        private readonly string _reason;

        public NotConfiguredProvider(ChannelType channel, string reason)
        {
            _channel = channel;
            _reason = reason;
        }

        public ChannelType Channel => _channel;

        public string Name => "None";

        public Task<ProviderResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken)
        {
            return Task.FromResult(new ProviderResult(false, _reason));
        }
    }
}
