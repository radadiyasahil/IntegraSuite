using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models.Enums;

namespace IntegraSuite.Models
{
    /// <summary>
    /// Configuration for subscription plans - stores pricing and feature limits
    /// This can be stored in database or configuration files
    /// </summary>
    public class SubscriptionPlanConfiguration : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // Plan identifier
        public SubscriptionPlan PlanType { get; set; }
        public string PlanName { get; set; }
        public string Description { get; set; }

        // Pricing configuration
        public decimal BasePrice { get; set; } // Base monthly price
        public string Currency { get; set; } = "USD"; // ISO currency code (USD, EUR, INR, etc.)

        // Feature limits
        public int MaxDivisions { get; set; }
        public int MaxUsers { get; set; }
        public int? MaxStorageGB { get; set; } // Storage limit in GB
        public int? MaxTransactionsPerMonth { get; set; } // Transaction limit
        public long? MaxDataStorage { get; set; } // Maximum data storage in bytes

        // Module pricing (if modules are charged separately) - Module ID -> Price mapping
        public Dictionary<string, decimal> ModulePricing { get; set; } = new Dictionary<string, decimal>();

        // Included modules (Module IDs that come with the plan)
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string> IncludedModuleIds { get; set; } = new List<string>();
        
        // Optional: Store module codes for quick lookup
        public List<string> IncludedModuleCodes { get; set; } = new List<string>();

        // Billing cycle discounts (discount percentage)
        public Dictionary<BillingCycle, decimal> BillingCycleDiscounts { get; set; } = new Dictionary<BillingCycle, decimal>();

        // Additional features
        public bool HasAdvancedReporting { get; set; }
        public bool HasAPIAccess { get; set; }
        public bool HasPrioritySupport { get; set; }
        public bool HasCustomIntegrations { get; set; }

        // Plan validity
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; } // Null means currently active

        // Metadata
        public bool IsActive { get; set; } // Whether this plan configuration is currently active
        public int DisplayOrder { get; set; } // For UI display ordering
    }
}

