using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Inventory
{
    /// <summary>
    /// Stock Ledger - Stock movement tracking for each product
    /// </summary>
    public class StockLedger : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public DateTime TransactionDate { get; set; }
        public StockMovementType MovementType { get; set; } // In, Out, Transfer, Adjustment
        public decimal Quantity { get; set; } // Positive for In, Negative for Out
        // BalanceQuantity can be calculated as running balance from previous stock ledger entries

        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } // Reference to Product collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DivisionId { get; set; } // Reference to Division collection (warehouse/branch)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReferenceId { get; set; } // Reference to source document (GRN, Sales, Transfer, etc.)
        // CompanyId and PeriodId can be derived from ProductId via Product model
    }
}

