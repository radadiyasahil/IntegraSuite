using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.CRM
{
    /// <summary>
    /// Ticket - Support ticket/customer service ticket
    /// </summary>
    public class Ticket : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string TicketNumber { get; set; } = null!; // TKT-2024-001
        public string Subject { get; set; } = null!;
        public string Description { get; set; } = null!;

        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CustomerId { get; set; } // Reference to Customer collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? AssignedToUserId { get; set; } // Reference to User collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CreatedByUserId { get; set; } // Reference to User collection

        public DateTime? ResolvedDate { get; set; }
        public string? Resolution { get; set; }

        // CompanyId can be derived from CustomerId -> Customer or CreatedByUserId -> User
    }
}

