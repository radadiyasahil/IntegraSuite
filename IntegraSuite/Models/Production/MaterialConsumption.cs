using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Production
{
    /// <summary>
    /// Material Consumption - Actual material consumed during production
    /// </summary>
    public class MaterialConsumption : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public DateTime ConsumptionDate { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductionOrderId { get; set; } = null!; // Reference to ProductionOrder collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string MaterialProductId { get; set; } = null!; // Reference to Product collection (raw material)

        public decimal ConsumedQuantity { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DivisionId { get; set; } // Reference to Division collection

        public string? Remarks { get; set; }

        // CompanyId and PeriodId can be derived from ProductionOrderId -> ProductionOrder
    }
}

