using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.HR
{
    /// <summary>
    /// Payroll Processing - Employee payroll records
    /// </summary>
    public class Payroll : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string PayrollNumber { get; set; } // PR-2024-001
        public DateTime PayPeriodStartDate { get; set; }
        public DateTime PayPeriodEndDate { get; set; }
        public decimal GrossSalary { get; set; }
        public decimal Deductions { get; set; }
        // NetSalary can be calculated (GrossSalary - Deductions)
        public PaymentMethod PaymentMethod { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string EmployeeId { get; set; } // Reference to Employee collection (CompanyId and PeriodId can be derived from Employee)
    }
}

