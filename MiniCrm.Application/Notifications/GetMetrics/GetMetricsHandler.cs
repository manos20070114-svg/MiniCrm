using MiniCrm.Application.Contracts.Repositories;
using MiniCrm.Application.Storage;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Application.Notifications.GetMetrics
{
    public class GetMetricsHandler
    {
        private readonly IContactRepository _contactRepository;
        private readonly INotificationRepository _history;

        public GetMetricsHandler(IContactRepository contactRepository, INotificationRepository history)
        {
            _contactRepository = contactRepository;
            _history = history;
        }

        public async Task<MetricsDto> HandleAsync(GetMetricsQuery query, CancellationToken cancellationToken)
        {
            // We only need the count, so we ask for the smallest page possible.
            var contacts = await _contactRepository.SearchAsync(1, 1, null, cancellationToken);

            var history = await _history.GetAllAsync(cancellationToken);

            var succeeded = history.Count(r => r.Status == NotificationStatus.Succeeded);
            var failed = history.Count(r => r.Status == NotificationStatus.Failed);

            // Every channel appears, even with zero sends, so the chart always has the same bars.
            var byChannel = Enum.GetValues<ChannelType>()
                .Select(channel => new ChannelMetricsDto(
                    channel,
                    history.Count(r => r.Channel == channel && r.Status == NotificationStatus.Succeeded),
                    history.Count(r => r.Channel == channel && r.Status == NotificationStatus.Failed)))
                .ToList();

            return new MetricsDto(contacts.TotalCount, history.Count, succeeded, failed, byChannel);
        }
    }
}
