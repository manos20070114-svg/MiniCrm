using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Infrastructure.Notifications.Providers
{
    public class NotificationProviderFactory : INotificationProviderFactory
    {
        private readonly IEnumerable<INotificationProvider> _providers;
        private readonly IConfiguration _configuration;
        private readonly ILogger<NotificationProviderFactory> _logger;

        public NotificationProviderFactory(IEnumerable<INotificationProvider> providers, IConfiguration configuration, ILogger<NotificationProviderFactory> logger)
        {
            _providers = providers;
            _configuration = configuration;
            _logger = logger;
        } 

        public INotificationProvider Resolve(ChannelType channel)
        {
            var wanted = _configuration[$"Notifications:Providers:{channel}"];
            var provider = _providers.FirstOrDefault(p => p.Channel == channel && p.Name == wanted);
            if (provider is null) { _logger.LogWarning("No provider '{wanted}' configured for {channel}", wanted, channel); return new NotConfiguredProvider(channel, $"No provider '{wanted}' configured for {channel}"); }
            return provider;
        }

    }
}
