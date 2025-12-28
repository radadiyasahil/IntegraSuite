using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Finance
{
    /// <summary>
    /// Voucher Entry - Accounting voucher/transaction entries
    /// </summary>
    public class VoucherEntry : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string VoucherNumber { get; set; } = null!; // VCH-2024-001
        public DateTime VoucherDate { get; set; }
        public VoucherType VoucherType { get; set; }
        public string? ReferenceNumber { get; set; } // External reference number
        public string? Narration { get; set; } // Description/remarks

        /// <summary>
        /// List of voucher line items (debit and credit entries)
        /// </summary>
        public List<VoucherLineItem> LineItems { get; set; } = new List<VoucherLineItem>();

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CreatedByUserId { get; set; } // Reference to User collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ApprovedByUserId { get; set; } // Reference to User collection
        public DateTime? PostedDate { get; set; }
        public string? CompanyId { get; set; }
        public string? PeriodId { get; set; }
    }

    /// <summary>
    /// Individual line item in a voucher entry
    /// </summary>
    public class VoucherLineItem
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string AccountId { get; set; } = null!; // Reference to ChartOfAccount collection

        public decimal DebitAmount { get; set; } = 0;
        public decimal CreditAmount { get; set; } = 0;
        public string? Description { get; set; } // Line item description

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReferenceId { get; set; } // Reference to source document (PurchaseOrder, SalesOrder, etc.)
        public string? ReferenceType { get; set; } // Type of reference (e.g., "PurchaseOrder", "SalesOrder")
    }
}

