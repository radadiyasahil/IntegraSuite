using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Finance
{
    /// <summary>
    /// Bank & Cash Register - Bank and cash account transactions
    /// </summary>
    public class BankCashRegister : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string TransactionNumber { get; set; } = null!; // BCR-2024-001
        public DateTime TransactionDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = null!; // "Deposit", "Withdrawal", "Transfer"

        [BsonRepresentation(BsonType.ObjectId)]
        public string AccountId { get; set; } = null!; // Reference to ChartOfAccount collection (Bank/Cash account)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? VoucherEntryId { get; set; } // Reference to VoucherEntry collection (if created from voucher)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReferenceId { get; set; } // Reference to source document (PaymentCollection, SupplierBill, etc.)
        public string? ReferenceType { get; set; } // Type of reference

        public string? ReferenceNumber { get; set; } // Cheque number, Transaction ID, etc.
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; } // Bank account number
        public string? Remarks { get; set; }
        // BalanceAfterTransaction can be calculated as running balance from previous transactions

        // CompanyId and PeriodId can be derived from AccountId -> ChartOfAccount
        // PeriodId can also be calculated from TransactionDate
    }
}

