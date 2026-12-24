using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Domain.Enums;
using MiniCrm.Infrastructure.Notifications.Providers;
using MiniCrm.Tests.Fakes;

namespace MiniCrm.Tests.Notifications
{
    public class ProviderFactoryTests
    {
        // Builds the factory with an "appsettings" that lives in memory.
        private static NotificationProviderFactory CreateFactory(Dictionary<string, string?> settings, params INotificationProvider[] providers)
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
            return new NotificationProviderFactory(providers, configuration, NullLogger<NotificationProviderFactory>.Instance);
        }

        [Fact]
        public void Resolve_ReturnsTheProviderNamedInSettings()
        {
            var smtp = new FakeProvider(ChannelType.Email, "Smtp", new ProviderResult(true, null));
            var other = new FakeProvider(ChannelType.Email, "SendGrid", new ProviderResult(true, null));
            var factory = CreateFactory(new() { ["Notifications:Providers:Email"] = "Smtp" }, other, smtp);

            var provider = factory.Resolve(ChannelType.Email);

            Assert.Same(smtp, provider);
        }

        [Fact]
        public void Resolve_IgnoresAProviderWithTheRightNameButAnotherChannel()
        {
            var smsSmtp = new FakeProvider(ChannelType.Sms, "Smtp", new ProviderResult(true, null));
            var factory = CreateFactory(new() { ["Notifications:Providers:Email"] = "Smtp" }, smsSmtp);

            var provider = factory.Resolve(ChannelType.Email);

            Assert.IsType<NotConfiguredProvider>(provider);
        }

        [Fact]
        public async Task Resolve_WhenSettingsSayNone_ReturnsNotConfiguredThatFailsHonestly()
        {
            var factory = CreateFactory(new() { ["Notifications:Providers:Sms"] = "None" });

            var provider = factory.Resolve(ChannelType.Sms);
            var result = await provider.SendAsync(new NotificationMessage(Guid.NewGuid(), "a@b.gr", "69", null, "x"), CancellationToken.None);

            Assert.IsType<NotConfiguredProvider>(provider);
            Assert.Equal("None", provider.Name);
            Assert.Equal(ChannelType.Sms, provider.Channel);
            Assert.False(result.Success);
            Assert.Contains("Sms", result.Error);
        }

        [Fact]
        public void Resolve_WhenTheKeyIsMissing_ReturnsNotConfigured()
        {
            var factory = CreateFactory(new());

            var provider = factory.Resolve(ChannelType.Viber);

            Assert.IsType<NotConfiguredProvider>(provider);
        }
    }
}
