using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Master
{
    /// <summary>
    /// Category master for product/item categorization
    /// </summary>
    public class Category : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string CategoryName { get; set; }
      

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompanyId { get; set; } // Reference to Company collection

        public int PeriodId { get; set; } // Reference to Period collection
    }
}

