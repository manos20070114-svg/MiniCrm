using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.GetMetrics;
using MiniCrm.Domain.Enums;
using MiniCrm.Tests.Fakes;

namespace MiniCrm.Tests.Notifications
{
    public class GetMetricsHandlerTests
    {
        private readonly FakeContactRepository _contacts = new();
        private readonly FakeNotificationRepository _history = new();
        private readonly CancellationToken _ct = CancellationToken.None;

        private GetMetricsHandler CreateHandler() => new(_contacts, _history);

        private void AddResult(ChannelType channel, NotificationStatus status)
            => _history.Saved.Add(new NotificationResult(Guid.NewGuid(), channel, status, "Fake", null, DateTime.UtcNow));

        [Fact]
        public async Task Metrics_WithNoData_ReturnsZeros_AndEveryChannel()
        {
            var metrics = await CreateHandler().HandleAsync(new GetMetricsQuery(), _ct);

            Assert.Equal(0, metrics.TotalContacts);
            Assert.Equal(0, metrics.TotalSent);
            Assert.Equal(0, metrics.Succeeded);
            Assert.Equal(0, metrics.Failed);
            Assert.Equal(Enum.GetValues<ChannelType>().Length, metrics.ByChannel.Count);
            Assert.All(metrics.ByChannel, c => Assert.Equal(0, c.Succeeded + c.Failed));
        }

        [Fact]
        public async Task Metrics_CountsContactsAndResults_PerChannel()
        {
            _contacts.Seed("Maria", "Papadopoulou", "maria@test.gr", null);
            _contacts.Seed("Nikos", "Georgiou", "nikos@test.gr", null);
            AddResult(ChannelType.Email, NotificationStatus.Succeeded);
            AddResult(ChannelType.Email, NotificationStatus.Succeeded);
            AddResult(ChannelType.Email, NotificationStatus.Failed);
            AddResult(ChannelType.Sms, NotificationStatus.Failed);

            var metrics = await CreateHandler().HandleAsync(new GetMetricsQuery(), _ct);

            Assert.Equal(2, metrics.TotalContacts);
            Assert.Equal(4, metrics.TotalSent);
            Assert.Equal(2, metrics.Succeeded);
            Assert.Equal(2, metrics.Failed);

            var email = metrics.ByChannel.Single(c => c.Channel == ChannelType.Email);
            Assert.Equal(2, email.Succeeded);
            Assert.Equal(1, email.Failed);

            var sms = metrics.ByChannel.Single(c => c.Channel == ChannelType.Sms);
            Assert.Equal(0, sms.Succeeded);
            Assert.Equal(1, sms.Failed);

            var viber = metrics.ByChannel.Single(c => c.Channel == ChannelType.Viber);
            Assert.Equal(0, viber.Succeeded + viber.Failed);
        }
    }
}
