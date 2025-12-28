using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Procurement
{
    /// <summary>
    /// Purchase Order - Order placed with supplier
    /// </summary>
    public class PurchaseOrder : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string OrderNumber { get; set; } // PO-2024-001
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public decimal TotalAmount { get; set; }
        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
        public string? OrderPdfId { get; set; } // Google Drive file ID for generated purchase order PDF

        [BsonRepresentation(BsonType.ObjectId)]
        public string SupplierId { get; set; } // Reference to Supplier collection (CompanyId and PeriodId can be derived from Supplier)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? RequestedByUserId { get; set; } // Reference to User collection (who created the request/order)
    }
}

