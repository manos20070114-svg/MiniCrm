using Azure;
using Azure.Data.Tables;

namespace MiniCrm.Infrastructure.Storage
{
    // One row in the "Notifications" table.
    // Table Storage only stores simple types, so the enums are saved as text.
    public class NotificationEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "";   // the ContactId: one "drawer" per contact
        public string RowKey { get; set; } = "";         // a new Guid per send: unique inside the drawer
        public string Channel { get; set; } = "";        // ChannelType as text, e.g. "Email"
        public string Status { get; set; } = "";         // NotificationStatus as text, e.g. "Succeeded"
        public string Provider { get; set; } = "";
        public string? Error { get; set; }
        public DateTime SentAtUtc { get; set; }
        public DateTimeOffset? Timestamp { get; set; }   // filled by Azure
        public ETag ETag { get; set; }                   // used by Azure
    }
}
