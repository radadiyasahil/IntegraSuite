using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Finance
{
    /// <summary>
    /// Ledger - Account ledger entries (can be derived from VoucherEntry, but stored for performance)
    /// </summary>
    public class Ledger : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public DateTime TransactionDate { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string AccountId { get; set; } = null!; // Reference to ChartOfAccount collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string VoucherEntryId { get; set; } = null!; // Reference to VoucherEntry collection
        // VoucherNumber, VoucherType, ReferenceNumber can be derived from VoucherEntryId

        public decimal DebitAmount { get; set; } = 0;
        public decimal CreditAmount { get; set; } = 0;
        // Balance can be calculated as running balance from previous ledger entries

        public string? Narration { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReferenceId { get; set; } // Reference to source document
        public string? ReferenceType { get; set; } // Type of reference

        // CompanyId and PeriodId can be derived from AccountId -> ChartOfAccount
        // PeriodId can also be calculated from TransactionDate
    }
}

