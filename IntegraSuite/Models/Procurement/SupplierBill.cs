using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Procurement
{
    /// <summary>
    /// Supplier Bill Entry - Bill received from supplier
    /// </summary>
    public class SupplierBill : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string BillNumber { get; set; } // Bill-2024-001 (internal)
        public string SupplierBillNumber { get; set; } // Bill number from supplier
        public DateTime BillDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public string? BillPdfId { get; set; } // Google Drive file ID for uploaded supplier bill PDF

        [BsonRepresentation(BsonType.ObjectId)]
        public string SupplierId { get; set; } // Reference to Supplier collection (CompanyId and PeriodId can be derived from Supplier)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? GRNId { get; set; } // Reference to GoodsReceiptNote collection
    }
}

