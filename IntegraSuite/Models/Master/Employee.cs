using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Master
{
    /// <summary>
    /// Employee master (Basic Info)
    /// </summary>
    public class Employee : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
       
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DepartmentId { get; set; } // Reference to Department collection

        public Designation? Designation { get; set; } // Employee designation

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompanyId { get; set; } // Reference to Company collection

        public int PeriodId { get; set; } // Reference to Period collection
    }
}

