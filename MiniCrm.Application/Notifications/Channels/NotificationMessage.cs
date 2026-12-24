namespace MiniCrm.Application.Notifications.Channels
{
    public record NotificationMessage(Guid ContactId, string Email, string? PhoneNumber, string? Subject, string Body);

}
