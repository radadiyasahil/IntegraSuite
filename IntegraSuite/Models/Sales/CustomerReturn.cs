using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Sales
{
    /// <summary>
    /// Customer Return - Goods returned by customer
    /// </summary>
    public class CustomerReturn : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string ReturnNumber { get; set; } // CR-2024-001
        public DateTime ReturnDate { get; set; }
        public string ReturnReason { get; set; } // e.g., "Damaged", "Defective", "Wrong Item", "Customer Request"
        public string? Remarks { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string CustomerId { get; set; } // Reference to Customer collection (CompanyId and PeriodId can be derived from Customer)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? SalesOrderId { get; set; } // Reference to SalesOrder collection (optional)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DivisionId { get; set; } // Reference to Division collection (warehouse/branch where goods are returned)
    }
}

