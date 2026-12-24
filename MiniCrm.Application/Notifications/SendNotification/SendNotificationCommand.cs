using MiniCrm.Domain.Enums;

namespace MiniCrm.Application.Notifications.SendNotification
{
    public record SendNotificationCommand(Guid ContactId, List<ChannelType> Channels, string? Subject, string Body);

}
