using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Master
{
    /// <summary>
    /// Unit master for measurement units (KG, LTR, PCS, etc.)
    /// </summary>
    public class Unit : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string UnitName { get; set; }
        public string? UnitCode { get; set; }
        public string? Symbol { get; set; } // e.g., "KG", "LTR", "PCS"

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompanyId { get; set; } // Reference to Company collection

        public int PeriodId { get; set; } // Reference to Period collection
    }
}

