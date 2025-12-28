using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Procurement
{
    /// <summary>
    /// Goods Receipt Note (GRN) - Receipt of goods from supplier
    /// </summary>
    public class GoodsReceiptNote : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string GRNNumber { get; set; } // GRN-2024-001
        public DateTime ReceiptDate { get; set; }
        public string? ReferenceNumber { get; set; } // Supplier invoice/challan number
        public string? Remarks { get; set; }
        public string? GrnPdfId { get; set; } // Google Drive file ID for generated GRN PDF

        [BsonRepresentation(BsonType.ObjectId)]
        public string? PurchaseOrderId { get; set; } // Reference to PurchaseOrder collection (optional - goods may come without PO)

        [BsonRepresentation(BsonType.ObjectId)]
        public string SupplierId { get; set; } // Reference to Supplier collection (CompanyId and PeriodId can be derived from Supplier)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DivisionId { get; set; } // Reference to Division collection (warehouse/branch)
    }
}

