using MiniCrm.Domain.Enums;

namespace MiniCrm.Application.Notifications.Providers
{
    public interface INotificationProviderFactory
    {
        INotificationProvider Resolve(ChannelType channel);
    }
}
