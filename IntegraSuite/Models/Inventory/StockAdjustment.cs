using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Inventory
{
    /// <summary>
    /// Stock Adjustment - Adjust stock quantities (increase/decrease due to damage, loss, found, etc.)
    /// </summary>
    public class StockAdjustment : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string AdjustmentNumber { get; set; } // SA-2024-001
        public DateTime AdjustmentDate { get; set; }
        public string AdjustmentReason { get; set; } // e.g., "Damaged", "Lost", "Found", "Expired"
        public string? Remarks { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DivisionId { get; set; } // Reference to Division collection (warehouse/branch)
        // CompanyId can be derived from DivisionId via Division model
        // PeriodId can be derived from Company's CurrentPeriodId or calculated from AdjustmentDate
    }
}


