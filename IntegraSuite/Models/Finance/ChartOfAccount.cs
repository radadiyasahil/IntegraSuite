using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Finance
{
    /// <summary>
    /// Chart of Accounts - Master data for accounting accounts
    /// </summary>
    public class ChartOfAccount : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string AccountCode { get; set; } = null!; // Unique account code (e.g., "1001", "2001")
        public string AccountName { get; set; } = null!;
        public AccountType AccountType { get; set; }
        public string? Description { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ParentAccountId { get; set; } // Reference to parent account for hierarchical structure

        public decimal OpeningBalance { get; set; } = 0;
        // CurrentBalance can be calculated from Ledger entries (OpeningBalance + sum of all transactions)
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } // For UI display ordering

        public string? CompanyId { get; set; }

        // CompanyId and PeriodId can be derived from Company context
        // CompanyId is available from the company context when querying
        // PeriodId can be derived from Company's CurrentPeriodId or calculated from dates
    }
}

