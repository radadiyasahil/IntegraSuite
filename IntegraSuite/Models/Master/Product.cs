using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Master
{
    /// <summary>
    /// Product/Item master
    /// </summary>
    public class Product : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string ProductName { get; set; }
        public string? ProductCode { get; set; }
        public string? Description { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CategoryId { get; set; } // Reference to Category collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? UnitId { get; set; } // Reference to Unit collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? BrandId { get; set; } // Reference to Brand collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompanyId { get; set; } // Reference to Company collection

        public int PeriodId { get; set; } // Reference to Period collection
    }
}

