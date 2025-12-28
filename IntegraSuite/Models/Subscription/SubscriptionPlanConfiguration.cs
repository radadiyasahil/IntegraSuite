using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Subscription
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

        // Feature limits
        public int MaxDivisions { get; set; }
        public int MaxUsers { get; set; }

        // Module pricing (if modules are charged separately) - Module ID -> Price mapping
        public Dictionary<string, decimal> ModulePricing { get; set; } = new Dictionary<string, decimal>();

        // Included modules (Module IDs that come with the plan)
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string> IncludedModuleIds { get; set; } = new List<string>();
        
        // Optional: Store module codes for quick lookup
        public List<string> IncludedModuleCodes { get; set; } = new List<string>();

        // Billing cycle discounts (discount percentage)  // monthly, quarterly, anually
        public Dictionary<BillingCycle, decimal> BillingCycleDiscounts { get; set; } = new Dictionary<BillingCycle, decimal>();

        // Plan validity
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; } // Null means currently active

        // Metadata
        public int DisplayOrder { get; set; } // For UI display ordering
    }
}

