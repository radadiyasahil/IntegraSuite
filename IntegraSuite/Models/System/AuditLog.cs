using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.System
{
    /// <summary>
    /// Audit Log - System audit trail for compliance and tracking
    /// </summary>
    public class AuditLog : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public AuditActionType ActionType { get; set; }
        public string EntityType { get; set; } = null!; // e.g., "PurchaseOrder", "SalesOrder", "Employee"

        [BsonRepresentation(BsonType.ObjectId)]
        public string? EntityId { get; set; } // Reference to the entity that was modified

        [BsonRepresentation(BsonType.ObjectId)]
        public string? UserId { get; set; } // Reference to User collection (who performed the action)
        // UserName and UserEmail can be derived from UserId

        public string? Description { get; set; } // Action description
        public string? OldValues { get; set; } // JSON string of old values (for updates)
        public string? NewValues { get; set; } // JSON string of new values (for updates)

        public DateTime ActionDate { get; set; }
        public string? IpAddress { get; set; } // IP address of the user
        public string? UserAgent { get; set; } // Browser/client information
        // CompanyId can be derived from EntityId -> Entity (PurchaseOrder, SalesOrder, etc.)

        public Dictionary<string, string>? Metadata { get; set; } // Additional metadata
    }
}

