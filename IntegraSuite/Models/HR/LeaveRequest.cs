using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.HR
{
    /// <summary>
    /// Leave Management - Employee leave requests
    /// </summary>
    public class LeaveRequest : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string LeaveRequestNumber { get; set; } // LR-2024-001
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public LeaveType LeaveType { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public string? Reason { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string EmployeeId { get; set; } // Reference to Employee collection (CompanyId and PeriodId can be derived from Employee)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ApprovedByUserId { get; set; } // Reference to User collection (who approved/rejected)
    }
}

