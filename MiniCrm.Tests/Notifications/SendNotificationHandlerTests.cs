using Microsoft.Extensions.Logging.Abstractions;
using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.GetNotificationHistory;
using MiniCrm.Application.Notifications.SendNotification;
using MiniCrm.Domain.Enums;
using MiniCrm.Tests.Fakes;

namespace MiniCrm.Tests.Notifications
{
    public class SendNotificationHandlerTests
    {
        private readonly FakeContactRepository _contacts = new();
        private readonly FakeNotificationRepository _history = new();
        private readonly FakeChannel _email = new(ChannelType.Email);
        private readonly FakeChannel _sms = new(ChannelType.Sms);
        private readonly CancellationToken _ct = CancellationToken.None;

        private SendNotificationHandler CreateHandler(params INotificationChannel[] channels)
            => new(_contacts, channels, _history, NullLogger<SendNotificationHandler>.Instance);

        [Fact]
        public async Task Send_WhenContactDoesNotExist_ThrowsNotFound()
        {
            var handler = CreateHandler(_email);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                handler.HandleAsync(new SendNotificationCommand(Guid.NewGuid(), new() { ChannelType.Email }, "Hi", "Body"), _ct));
        }

        [Fact]
        public async Task Send_ToTwoChannels_ReturnsOneResultPerChannel_InOrder()
        {
            var maria = _contacts.Seed("Maria", "Papadopoulou", "maria@test.gr", "6900000000");
            var handler = CreateHandler(_email, _sms);

            var results = await handler.HandleAsync(
                new SendNotificationCommand(maria.Id, new() { ChannelType.Email, ChannelType.Sms }, "Hi", "Body"), _ct);

            Assert.Equal(2, results.Count);
            Assert.Equal(ChannelType.Email, results[0].Channel);
            Assert.Equal(ChannelType.Sms, results[1].Channel);
            Assert.Equal(1, _email.Calls);
            Assert.Equal(1, _sms.Calls);
        }

        [Fact]
        public async Task Send_OnlyCallsTheChannelsThatWereAskedFor()
        {
            var maria = _contacts.Seed("Maria", "Papadopoulou", "maria@test.gr");
            var handler = CreateHandler(_email, _sms);

            await handler.HandleAsync(new SendNotificationCommand(maria.Id, new() { ChannelType.Email }, "Hi", "Body"), _ct);

            Assert.Equal(1, _email.Calls);
            Assert.Equal(0, _sms.Calls);
        }

        [Fact]
        public async Task Send_ToAnUnknownChannel_ReturnsFailedInsteadOfCrashing()
        {
            var maria = _contacts.Seed("Maria", "Papadopoulou", "maria@test.gr");
            var handler = CreateHandler(_email);

            var results = await handler.HandleAsync(
                new SendNotificationCommand(maria.Id, new() { (ChannelType)99, ChannelType.Email }, "Hi", "Body"), _ct);

            Assert.Equal(NotificationStatus.Failed, results[0].Status);
            Assert.Contains("Unknown channel", results[0].Error);
            Assert.Equal(NotificationStatus.Succeeded, results[1].Status); // the rest still works
        }

        [Fact]
        public async Task Send_SavesEveryResultToHistory()
        {
            var maria = _contacts.Seed("Maria", "Papadopoulou", "maria@test.gr", "6900000000");
            var handler = CreateHandler(_email, _sms);

            await handler.HandleAsync(new SendNotificationCommand(maria.Id, new() { ChannelType.Email, ChannelType.Sms }, "Hi", "Body"), _ct);

            Assert.Equal(2, _history.Saved.Count);
            Assert.All(_history.Saved, r => Assert.Equal(maria.Id, r.ContactId));
        }

        [Fact]
        public async Task Send_WhenHistoryStorageIsDown_StillReturnsTheResults()
        {
            var maria = _contacts.Seed("Maria", "Papadopoulou", "maria@test.gr");
            _history.ThrowOnSave = true;
            var handler = CreateHandler(_email);

            var results = await handler.HandleAsync(new SendNotificationCommand(maria.Id, new() { ChannelType.Email }, "Hi", "Body"), _ct);

            Assert.Equal(NotificationStatus.Succeeded, Assert.Single(results).Status);
        }

        [Fact]
        public async Task History_WhenContactDoesNotExist_ThrowsNotFound()
        {
            var handler = new GetNotificationHistoryHandler(_contacts, _history);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                handler.HandleAsync(new GetNotificationHistoryQuery(Guid.NewGuid()), _ct));
        }

        [Fact]
        public async Task History_ReturnsOnlyThatContactsResults()
        {
            var maria = _contacts.Seed("Maria", "Papadopoulou", "maria@test.gr");
            var nikos = _contacts.Seed("Nikos", "Papadopoulos", "nikos@test.gr");
            await CreateHandler(_email).HandleAsync(new SendNotificationCommand(maria.Id, new() { ChannelType.Email }, "Hi", "Body"), _ct);
            await CreateHandler(_email).HandleAsync(new SendNotificationCommand(nikos.Id, new() { ChannelType.Email }, "Hi", "Body"), _ct);
            var handler = new GetNotificationHistoryHandler(_contacts, _history);

            var history = await handler.HandleAsync(new GetNotificationHistoryQuery(maria.Id), _ct);

            Assert.Equal(maria.Id, Assert.Single(history).ContactId);
        }
    }
}
