using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Core
{
    /// <summary>
    /// Company model for multiple branches/organizations
    /// </summary>
    public class Company : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // ========== Basic Information ==========
        public string CompanyName { get; set; }
        public string? CompanyCode { get; set; } // Unique company code
        public string? Description { get; set; }

        // ========== Contact Information ==========
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Website { get; set; }

        // ========== Address Information ==========
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }

        // ========== Legal/Registration Information ==========
        public string? GSTNumber { get; set; }
        public string? PANNumber { get; set; }
        public string? RegistrationNumber { get; set; }

        // ========== Reference ==========
        [BsonRepresentation(BsonType.ObjectId)]
        public string? SubscriptionId { get; set; } // Reference to Subscription collection
        
        [BsonRepresentation(BsonType.ObjectId)]
        public string? UserId { get; set; } // Reference to User collection - main contact person
        
        public int? CurrentPeriodId { get; set; } // Active financial year PeriodId for this company
    }
}

