using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Application.Storage;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Tests.Fakes
{
    // A provider that never touches the network. We decide in advance what it answers.
    public class FakeProvider : INotificationProvider
    {
        private readonly ProviderResult _answer;

        public FakeProvider(ChannelType channel, string name, ProviderResult answer)
        {
            Channel = channel;
            Name = name;
            _answer = answer;
        }

        public ChannelType Channel { get; }
        public string Name { get; }
        public List<NotificationMessage> Received { get; } = new();

        public Task<ProviderResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken)
        {
            Received.Add(notificationMessage);
            return Task.FromResult(_answer);
        }
    }

    // A factory that always hands out the provider we give it.
    public class FakeProviderFactory : INotificationProviderFactory
    {
        private readonly INotificationProvider _provider;
        public FakeProviderFactory(INotificationProvider provider) => _provider = provider;
        public INotificationProvider Resolve(ChannelType channel) => _provider;
    }

    // A channel that just reports success, used to test the handler on its own.
    public class FakeChannel : INotificationChannel
    {
        public FakeChannel(ChannelType channel) => Channel = channel;
        public ChannelType Channel { get; }
        public int Calls { get; private set; }

        public Task<NotificationResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(new NotificationResult(notificationMessage.ContactId, Channel,
                NotificationStatus.Succeeded, "Fake", null, DateTime.UtcNow));
        }
    }

    // History in memory. Can also pretend that the storage is down.
    public class FakeNotificationRepository : INotificationRepository
    {
        public bool ThrowOnSave { get; set; }
        public List<NotificationResult> Saved { get; } = new();

        public Task SaveAsync(NotificationResult result, CancellationToken ct)
        {
            if (ThrowOnSave)
            {
                throw new InvalidOperationException("Storage is down");
            }
            Saved.Add(result);
            return Task.CompletedTask;
        }

        public Task<List<NotificationResult>> GetByContactAsync(Guid contactId, CancellationToken ct)
            => Task.FromResult(Saved.Where(r => r.ContactId == contactId).ToList());

        public Task<List<NotificationResult>> GetAllAsync(CancellationToken ct)
            => Task.FromResult(Saved.ToList());
    }
}
