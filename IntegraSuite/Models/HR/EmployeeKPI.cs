using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.HR
{
    /// <summary>
    /// Employee KPIs - Key Performance Indicators for employees
    /// </summary>
    public class EmployeeKPI : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string KPIName { get; set; } // e.g., "Sales Target", "Customer Satisfaction", "Attendance"
        public string? Description { get; set; }
        public decimal TargetValue { get; set; }
        public decimal ActualValue { get; set; }
        public DateTime EvaluationDate { get; set; }
        public string? Remarks { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string EmployeeId { get; set; } // Reference to Employee collection (CompanyId and PeriodId can be derived from Employee)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? EvaluatedByUserId { get; set; } // Reference to User collection (who evaluated)
    }
}

