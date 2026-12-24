using MiniCrm.Domain.Enums;

namespace MiniCrm.Application.Notifications.Channels
{
    public record NotificationResult(Guid ContactId, ChannelType Channel, NotificationStatus Status, string Provider, string? Error, DateTime SentAtUtc);

}
