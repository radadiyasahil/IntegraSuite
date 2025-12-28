using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.System
{
    /// <summary>
    /// Activity Log - User activity tracking and monitoring
    /// </summary>
    public class ActivityLog : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = null!; // Reference to User collection
        // UserName and UserEmail can be derived from UserId

        public string ActivityType { get; set; } = null!; // e.g., "Login", "ViewReport", "ExportData", "Search"
        public string? Description { get; set; } // Activity description

        public string? Module { get; set; } // Module name (e.g., "Sales", "Purchase", "HR")
        public string? Page { get; set; } // Page/route accessed
        public string? Action { get; set; } // Specific action performed

        public DateTime ActivityDate { get; set; }
        public string? IpAddress { get; set; } // IP address of the user
        public string? UserAgent { get; set; } // Browser/client information
        public string? SessionId { get; set; } // Session identifier

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReferenceId { get; set; } // Reference to related entity
        public string? ReferenceType { get; set; } // Type of reference

        public Dictionary<string, string>? Metadata { get; set; } // Additional metadata (search terms, filters, etc.)

        // CompanyId can be derived from UserId -> User
    }
}

