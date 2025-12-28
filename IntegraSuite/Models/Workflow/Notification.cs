using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Workflow
{
    /// <summary>
    /// Notification - System notifications and alerts (OneSignal integration)
    /// </summary>
    public class Notification : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
        public NotificationType NotificationType { get; set; }
        public NotificationStatus Status { get; set; } = NotificationStatus.Unread;

        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = null!; // Reference to User collection (recipient)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReferenceId { get; set; } // Reference to related document/workflow
        public string? ReferenceType { get; set; } // Type of reference (e.g., "WorkflowInstance", "PurchaseOrder")

        public DateTime? ReadDate { get; set; }
        public DateTime? ArchivedDate { get; set; }

        // OneSignal specific fields
        public string? OneSignalNotificationId { get; set; } // OneSignal notification ID
        public bool IsPushed { get; set; } = false; // Whether notification was pushed to OneSignal
        public DateTime? PushedDate { get; set; }

        public Dictionary<string, string>? Metadata { get; set; } // Additional metadata for notification

        // CompanyId can be derived from UserId -> User
    }
}

