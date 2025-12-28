using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.CRM
{
    /// <summary>
    /// Lead - Potential customer/opportunity
    /// </summary>
    public class Lead : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string LeadName { get; set; } = null!;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CompanyName { get; set; }

        public LeadStatus Status { get; set; } = LeadStatus.New;
        public LeadSource Source { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? AssignedToUserId { get; set; } // Reference to User collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CustomerId { get; set; } // Reference to Customer collection (if converted)

        public decimal? EstimatedValue { get; set; }
        public string? Remarks { get; set; }

        // CompanyId can be derived from AssignedToUserId -> User
    }
}

