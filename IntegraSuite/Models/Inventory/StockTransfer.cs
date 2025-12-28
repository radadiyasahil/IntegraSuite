using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Inventory
{
    /// <summary>
    /// Stock Transfer - Transfer stock from one division to another
    /// </summary>
    public class StockTransfer : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string TransferNumber { get; set; } // ST-2024-001
        public DateTime TransferDate { get; set; }
        public string? Remarks { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string FromDivisionId { get; set; } // Reference to Division collection (source)

        [BsonRepresentation(BsonType.ObjectId)]
        public string ToDivisionId { get; set; } // Reference to Division collection (destination)
        // CompanyId can be derived from FromDivisionId or ToDivisionId via Division model
        // PeriodId can be derived from Company's CurrentPeriodId or calculated from TransferDate
    }
}

