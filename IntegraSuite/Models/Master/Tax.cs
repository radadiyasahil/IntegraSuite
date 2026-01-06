using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Master
{
    /// <summary>
    /// Tax master (GST Slabs)
    /// </summary>
    public class Tax : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string TaxName { get; set; } // e.g., "GST 5%", "GST 12%", "GST 18%"
        public string? TaxCode { get; set; }
        public decimal TaxRate { get; set; } // Tax percentage (e.g., 5, 12, 18)
        public string? Description { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompanyId { get; set; } // Reference to Company collection

        public int PeriodId { get; set; } // Reference to Period collection
    }
}

