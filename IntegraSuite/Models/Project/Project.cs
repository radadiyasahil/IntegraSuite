using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Project
{
    /// <summary>
    /// Project - Project management
    /// </summary>
    public class Project : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string ProjectCode { get; set; } = null!;
        public string ProjectName { get; set; } = null!;
        public string? Description { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;

        public decimal? Budget { get; set; }
        // TotalCost can be calculated from ProjectCost entries

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CustomerId { get; set; } // Reference to Customer collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ProjectManagerUserId { get; set; } // Reference to User collection

        public string? Remarks { get; set; }

        // CompanyId can be derived from CustomerId -> Customer or ProjectManagerUserId -> User
    }
}

