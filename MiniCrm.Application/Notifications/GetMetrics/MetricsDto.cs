using MiniCrm.Domain.Enums;

namespace MiniCrm.Application.Notifications.GetMetrics
{
    // What GET /api/metrics returns. Shape agreed with the dashboard page.
    public record MetricsDto(int TotalContacts, int TotalSent, int Succeeded, int Failed, List<ChannelMetricsDto> ByChannel);

    public record ChannelMetricsDto(ChannelType Channel, int Succeeded, int Failed);
}
