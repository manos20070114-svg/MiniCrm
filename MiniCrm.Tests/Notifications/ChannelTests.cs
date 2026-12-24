using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Domain.Enums;
using MiniCrm.Infrastructure.Notifications.Channels;
using MiniCrm.Tests.Fakes;

namespace MiniCrm.Tests.Notifications
{
    public class ChannelTests
    {
        private static readonly Guid ContactId = Guid.NewGuid();
        private readonly CancellationToken _ct = CancellationToken.None;

        private static NotificationMessage Message(string email = "maria@test.gr", string? phone = "6900000000")
            => new(ContactId, email, phone, "Hello", "Body text");

        [Fact]
        public async Task Email_WhenProviderSucceeds_ReturnsSucceededWithProviderName()
        {
            var provider = new FakeProvider(ChannelType.Email, "Smtp", new ProviderResult(true, null));
            var channel = new EmailNotificationChannel(new FakeProviderFactory(provider));

            var result = await channel.SendAsync(Message(), _ct);

            Assert.Equal(NotificationStatus.Succeeded, result.Status);
            Assert.Equal(ChannelType.Email, result.Channel);
            Assert.Equal("Smtp", result.Provider);
            Assert.Equal(ContactId, result.ContactId);
            Assert.Null(result.Error);
            Assert.Single(provider.Received);
        }

        [Fact]
        public async Task Email_WhenProviderFails_ReturnsFailedWithTheProviderError()
        {
            var provider = new FakeProvider(ChannelType.Email, "Smtp", new ProviderResult(false, "Connection refused"));
            var channel = new EmailNotificationChannel(new FakeProviderFactory(provider));

            var result = await channel.SendAsync(Message(), _ct);

            Assert.Equal(NotificationStatus.Failed, result.Status);
            Assert.Equal("Connection refused", result.Error);
        }

        [Fact]
        public async Task Email_WhenContactHasNoEmail_FailsWithoutCallingTheProvider()
        {
            var provider = new FakeProvider(ChannelType.Email, "Smtp", new ProviderResult(true, null));
            var channel = new EmailNotificationChannel(new FakeProviderFactory(provider));

            var result = await channel.SendAsync(Message(email: " "), _ct);

            Assert.Equal(NotificationStatus.Failed, result.Status);
            Assert.Equal("None", result.Provider);
            Assert.Empty(provider.Received); // no fake success, no provider call
        }

        [Fact]
        public async Task Sms_WhenContactHasNoPhone_FailsWithClearReason()
        {
            var provider = new FakeProvider(ChannelType.Sms, "Twilio", new ProviderResult(true, null));
            var channel = new SmsNotificationChannel(new FakeProviderFactory(provider));

            var result = await channel.SendAsync(Message(phone: null), _ct);

            Assert.Equal(NotificationStatus.Failed, result.Status);
            Assert.Equal("Contact has no phone number", result.Error);
            Assert.Empty(provider.Received);
        }

        [Fact]
        public async Task Viber_WhenContactHasNoPhone_Fails()
        {
            var provider = new FakeProvider(ChannelType.Viber, "Viber", new ProviderResult(true, null));
            var channel = new ViberNotificationChannel(new FakeProviderFactory(provider));

            var result = await channel.SendAsync(Message(phone: ""), _ct);

            Assert.Equal(NotificationStatus.Failed, result.Status);
            Assert.Empty(provider.Received);
        }

        [Fact]
        public async Task Webhook_NeedsNoContactData_AndUsesTheProvider()
        {
            var provider = new FakeProvider(ChannelType.Webhook, "Http", new ProviderResult(true, null));
            var channel = new WebhookNotificationChannel(new FakeProviderFactory(provider));

            var result = await channel.SendAsync(Message(phone: null), _ct);

            Assert.Equal(NotificationStatus.Succeeded, result.Status);
            Assert.Single(provider.Received);
        }

        [Theory]
        [InlineData(typeof(EmailNotificationChannel), ChannelType.Email)]
        [InlineData(typeof(SmsNotificationChannel), ChannelType.Sms)]
        [InlineData(typeof(ViberNotificationChannel), ChannelType.Viber)]
        [InlineData(typeof(WebhookNotificationChannel), ChannelType.Webhook)]
        public void EachChannel_ReportsItsOwnType(Type channelType, ChannelType expected)
        {
            var factory = new FakeProviderFactory(new FakeProvider(expected, "x", new ProviderResult(true, null)));
            var channel = (INotificationChannel)Activator.CreateInstance(channelType, factory)!;

            Assert.Equal(expected, channel.Channel);
        }
    }
}
