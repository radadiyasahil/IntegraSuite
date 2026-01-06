using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Core
{
    /// <summary>
    /// Division model for branches/divisions within a company
    /// Each company can have multiple divisions (some have 1 branch, some have 5 branches)
    /// </summary>
    public class Division : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // ========== Basic Information ==========
        public string DivisionName { get; set; }
        public string? DivisionCode { get; set; } // Unique division code within company
        public string? Description { get; set; }

        // ========== Contact Information ==========
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        // ========== Address Information ==========
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }

        // ========== Reference ==========
        [BsonRepresentation(BsonType.ObjectId)]
        public string CompanyId { get; set; } // Reference to Company collection (tenant-specific)
    }
}

