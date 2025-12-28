using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.HR
{
    /// <summary>
    /// Attendance Tracking - One record per day containing all employee attendance records
    /// CompanyId and PeriodId can be derived from EmployeeId via Employee model
    /// </summary>
    public class Attendance : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public DateTime AttendanceDate { get; set; }

        /// <summary>
        /// List of employee attendance records for this date
        /// </summary>
        public List<EmployeeAttendanceRecord> EmployeeRecords { get; set; } = new List<EmployeeAttendanceRecord>();
    }

    /// <summary>
    /// Individual employee attendance record within a day's attendance
    /// </summary>
    public class EmployeeAttendanceRecord
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string EmployeeId { get; set; } = null!; // Reference to Employee collection

        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent;
        public string? Remarks { get; set; }
    }
}

