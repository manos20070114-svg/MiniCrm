using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Contracts.Repositories;
using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Storage;

namespace MiniCrm.Application.Notifications.GetNotificationHistory
{
    public class GetNotificationHistoryHandler
    {
        private readonly IContactRepository _contactRepository;
        private readonly INotificationRepository _history;

        public GetNotificationHistoryHandler(IContactRepository contactRepository, INotificationRepository history)
        {
            _contactRepository = contactRepository;
            _history = history;
        }

        public async Task<List<NotificationResult>> HandleAsync(GetNotificationHistoryQuery query, CancellationToken cancellationToken)
        {
            var contact = await _contactRepository.GetByIdAsync(query.ContactId, cancellationToken);

            if (contact is null)
            {
                throw new NotFoundException($"Contact with id {query.ContactId} was not found");
            }

            return await _history.GetByContactAsync(query.ContactId, cancellationToken);
        }
    }
}
