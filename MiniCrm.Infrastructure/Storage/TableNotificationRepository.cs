using Azure.Data.Tables;
using Microsoft.Extensions.Configuration;
using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Storage;
using MiniCrm.Domain.Enums;

namespace MiniCrm.Infrastructure.Storage
{
    // Translator between the Application language (NotificationResult)
    // and the Azure language (NotificationEntity).
    public class TableNotificationRepository : INotificationRepository
    {
        private const string TableName = "Notifications";

        private readonly TableClient _table;
        private bool _tableReady;

        public TableNotificationRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Storage")
                ?? throw new InvalidOperationException("Connection string 'Storage' is missing.");

            _table = new TableClient(connectionString, TableName);
        }

        public async Task SaveAsync(NotificationResult result, CancellationToken ct)
        {
            await EnsureTableAsync(ct);

            var entity = new NotificationEntity
            {
                PartitionKey = result.ContactId.ToString(),
                RowKey = Guid.NewGuid().ToString(),
                Channel = result.Channel.ToString(),
                Status = result.Status.ToString(),
                Provider = result.Provider,
                Error = result.Error,
                SentAtUtc = DateTime.SpecifyKind(result.SentAtUtc, DateTimeKind.Utc)
            };

            await _table.AddEntityAsync(entity, ct);
        }

        public async Task<List<NotificationResult>> GetByContactAsync(Guid contactId, CancellationToken ct)
        {
            await EnsureTableAsync(ct);

            // Computed BEFORE the query: Azure's query translator can't run methods inside the lambda.
            var partitionKey = contactId.ToString();
            var results = new List<NotificationResult>();

            // Rows arrive page by page over the network, so the loop itself awaits.
            await foreach (var e in _table.QueryAsync<NotificationEntity>(x => x.PartitionKey == partitionKey, cancellationToken: ct))
            {
                results.Add(ToResult(e));
            }

            return results.OrderByDescending(r => r.SentAtUtc).ToList();
        }

        public async Task<List<NotificationResult>> GetAllAsync(CancellationToken ct)
        {
            await EnsureTableAsync(ct);

            var results = new List<NotificationResult>();

            // No filter: a full table scan. Fine for a small CRM; see DECISIONS.md.
            await foreach (var e in _table.QueryAsync<NotificationEntity>(cancellationToken: ct))
            {
                results.Add(ToResult(e));
            }

            return results;
        }

        // Azure row -> Application record (the opposite of what SaveAsync does).
        private static NotificationResult ToResult(NotificationEntity e) => new(
            Guid.Parse(e.PartitionKey),
            Enum.Parse<ChannelType>(e.Channel),
            Enum.Parse<NotificationStatus>(e.Status),
            e.Provider,
            e.Error,
            e.SentAtUtc);

        // Creates the table the first time only.
        private async Task EnsureTableAsync(CancellationToken ct)
        {
            if (_tableReady)
            {
                return;
            }

            await _table.CreateIfNotExistsAsync(ct);
            _tableReady = true;
        }
    }
}
