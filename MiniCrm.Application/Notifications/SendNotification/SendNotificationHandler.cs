using Microsoft.Extensions.Logging;
using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Contracts.Repositories;
using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Storage;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Application.Notifications.SendNotification
{
    public class SendNotificationHandler
    {
        private readonly IContactRepository _repository;
        private readonly IEnumerable<INotificationChannel> _channels;
        private readonly INotificationRepository _history;
        private readonly ILogger<SendNotificationHandler> _logger;

        public SendNotificationHandler(IContactRepository repository, IEnumerable<INotificationChannel> channels,
            INotificationRepository history, ILogger<SendNotificationHandler> logger)
        {
            _repository = repository;
            _channels = channels;
            _history = history;
            _logger = logger;
        }

        public async Task<List<NotificationResult>> HandleAsync(SendNotificationCommand notificationCommand, CancellationToken cancellationToken)
        {
            var contact = await _repository.GetByIdAsync(notificationCommand.ContactId, cancellationToken);

            if (contact is null)
            {
                throw new NotFoundException(
                    $"Contact with id {notificationCommand.ContactId} was not found");
            }

            var message = new NotificationMessage(contact.Id, contact.Email, contact.PhoneNumber, notificationCommand.Subject, notificationCommand.Body);

            var results = new List<NotificationResult>();

            foreach (var type in notificationCommand.Channels)
            {
                var channel = _channels.FirstOrDefault(m => m.Channel == type);

                NotificationResult result;

                if (channel is null)
                {
                    result = new NotificationResult(contact.Id, type, NotificationStatus.Failed,
                        "None", $"Unknown channel {type}", DateTime.UtcNow);
                }
                else
                {
                    result = await channel.SendAsync(message, cancellationToken);
                }

                results.Add(result);
                await SaveToHistoryAsync(result, cancellationToken);
            }

            return results;
        }

        // History is best-effort: if saving fails (e.g. Azurite is off), we log it,
        // but the send itself already happened, so the request must NOT fail.
        private async Task SaveToHistoryAsync(NotificationResult result, CancellationToken cancellationToken)
        {
            try
            {
                await _history.SaveAsync(result, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not save notification history for contact {ContactId} ({Channel})",
                    result.ContactId, result.Channel);
            }
        }
    }
}
