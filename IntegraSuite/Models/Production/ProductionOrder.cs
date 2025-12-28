using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Production
{
    /// <summary>
    /// Production Order - Manufacturing/production orders
    /// </summary>
    public class ProductionOrder : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string ProductionOrderNumber { get; set; } = null!; // PRO-2024-001
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedCompletionDate { get; set; }
        public ProductionOrderStatus Status { get; set; } = ProductionOrderStatus.Draft;

        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = null!; // Reference to Product collection (finished good)

        public decimal QuantityToProduce { get; set; }
        public decimal QuantityProduced { get; set; } = 0;

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DivisionId { get; set; } // Reference to Division collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? SalesOrderId { get; set; } // Reference to SalesOrder collection

        public string? Remarks { get; set; }

        // CompanyId and PeriodId can be derived from ProductId -> Product
    }
}

