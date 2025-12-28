using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Project
{
    /// <summary>
    /// Project Cost - Cost entries for projects
    /// </summary>
    public class ProjectCost : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public DateTime CostDate { get; set; }
        public string CostDescription { get; set; } = null!;
        public decimal Amount { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string ProjectId { get; set; } = null!; // Reference to Project collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? AccountId { get; set; } // Reference to ChartOfAccount collection (for accounting)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? VoucherEntryId { get; set; } // Reference to VoucherEntry collection (if linked to accounting)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CreatedByUserId { get; set; } // Reference to User collection

        public string? Remarks { get; set; }

        // CompanyId and PeriodId can be derived from ProjectId -> Project
    }
}

