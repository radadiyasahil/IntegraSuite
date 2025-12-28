using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.CRM
{
    /// <summary>
    /// CRM Activity - Customer relationship activities (calls, meetings, emails, etc.)
    /// </summary>
    public class CRMActivity : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public CRMActivityType ActivityType { get; set; }
        public string Subject { get; set; } = null!;
        public string? Description { get; set; }

        public DateTime ActivityDate { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CustomerId { get; set; } // Reference to Customer collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? LeadId { get; set; } // Reference to Lead collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? AssignedToUserId { get; set; } // Reference to User collection

        public string? Outcome { get; set; } // Result/outcome of the activity

        // CompanyId can be derived from CustomerId -> Customer or LeadId -> Lead
    }
}

