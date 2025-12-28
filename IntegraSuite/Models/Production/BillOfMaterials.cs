using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Production
{
    /// <summary>
    /// Bill of Materials (BOM) - Recipe/formula for manufacturing a product
    /// </summary>
    public class BillOfMaterials : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string BOMNumber { get; set; } = null!; // BOM-2024-001
        public string BOMName { get; set; } = null!;

        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = null!; // Reference to Product collection (finished good)

        [BsonRepresentation(BsonType.ObjectId)]
        public string MaterialProductId { get; set; } = null!; // Reference to Product collection (raw material)

        public decimal Quantity { get; set; } // Quantity of material required per unit of finished good

        public bool IsActive { get; set; } = true;

        // CompanyId and PeriodId can be derived from ProductId -> Product
    }
}

