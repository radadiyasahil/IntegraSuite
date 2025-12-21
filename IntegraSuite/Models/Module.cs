using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IntegraSuite.Models
{
    /// <summary>
    /// Module model representing available modules in IntegraSuite
    /// Simple and easy collection for module management
    /// </summary>
    public class Module : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // Module Code (unique identifier) - e.g., "SUBSCRIPTION", "USERS", "DIVISIONS"
        public string ModuleCode { get; set; }

        // Module Name (display name)
        public string ModuleName { get; set; }

        // Module Description
        public string? Description { get; set; }

        // Display order for UI
        public int DisplayOrder { get; set; }

        // Module availability
        public bool IsActive { get; set; } = true;
    }
}

