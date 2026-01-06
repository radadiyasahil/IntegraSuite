using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Master
{
    /// <summary>
    /// Supplier master
    /// </summary>
    public class Supplier : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string SupplierName { get; set; }
        public string? SupplierCode { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompanyId { get; set; } // Reference to Company collection

        public int PeriodId { get; set; } // Reference to Period collection
    }
}

