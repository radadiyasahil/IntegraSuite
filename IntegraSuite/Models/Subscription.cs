using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models.Enums;

namespace IntegraSuite.Models
{
    /// <summary>
    /// Subscription model representing an enterprise subscription to IntegraSuite
    /// </summary>
    public class Subscription : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // ========== Company/Organization Information ==========
        // Reference to Company collection
        [BsonRepresentation(BsonType.ObjectId)]
        public string CompanyId { get; set; }

        // ========== Plan Information ==========
        public SubscriptionPlan PlanType { get; set; }
        public string PlanName { get; set; }
        
        // Reference to plan configuration (optional, can be used to fetch plan details)
        [BsonRepresentation(BsonType.ObjectId)]
        public string? PlanConfigurationId { get; set; }

        // ========== Module Configuration ==========
        // Modules enabled under this subscription (storing Module IDs from Module collection)
        // This allows dynamic module management without code changes
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string> EnabledModuleIds { get; set; } = new List<string>();
        
        // Additional modules purchased separately (Module ID -> Price mapping)
        public Dictionary<string, decimal> AdditionalModulePricing { get; set; } = new Dictionary<string, decimal>();
        
        // Optional: Store module codes for quick lookup without joining (for performance)
        public List<string> EnabledModuleCodes { get; set; } = new List<string>();

        // ========== Feature Limits ==========
        public int MaxDivisions { get; set; }
        public int MaxUsers { get; set; }

        // ========== Pricing Information ==========
        public PricingInformation Pricing { get; set; } = new PricingInformation();

        // ========== Billing Information ==========
        public BillingCycle BillingCycle { get; set; } = BillingCycle.Monthly;
        public DateTime? LastBillingDate { get; set; }
        public DateTime? NextBillingDate { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public decimal? LastPaymentAmount { get; set; }

        // Auto-renewal settings
        public bool AutoRenewal { get; set; } = true;
        public bool IsTrial { get; set; } = false;

        // ========== Trial Period ==========
        public DateTime? TrialStartDate { get; set; }
        public DateTime? TrialEndDate { get; set; }
        public int TrialDays { get; set; } = 0; // Trial period in days

        // ========== Subscription Validity ==========
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? RenewalDate { get; set; }
        public DateTime? CancellationDate { get; set; }
        public string? CancellationReason { get; set; }

        // ========== Status ==========
        public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

        // ========== Payment Information ==========
        public string? PaymentReference { get; set; }
        public string? PaymentMethod { get; set; } // Credit Card, Bank Transfer, etc.
        public string? PaymentProvider { get; set; } // Stripe, PayPal, Razorpay, etc.
        public string? TransactionId { get; set; }
        public string? InvoiceNumber { get; set; }
        
        // Payment status
        public bool IsPaid { get; set; }
        public DateTime? PaymentDate { get; set; }

        // ========== Usage Tracking ==========
        // Current usage counts (can be updated periodically)
        public int CurrentUsersCount { get; set; } = 0;
        public int CurrentDivisionsCount { get; set; } = 0;
        public int CurrentTransactionsCount { get; set; } = 0; // Transactions this month/period
        public long CurrentStorageUsedBytes { get; set; } = 0;
        public DateTime? LastUsageUpdateDate { get; set; }

        // ========== Contract Information ==========
        public string? ContractNumber { get; set; }
        public DateTime? ContractStartDate { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public int ContractTermMonths { get; set; } // Contract term in months

        // ========== Support & Service Level ==========
        public bool HasPrioritySupport { get; set; }
        public bool HasAPIAccess { get; set; }
        public bool HasAdvancedReporting { get; set; }
        public bool HasCustomIntegrations { get; set; }

        // ========== Notes & Additional Information ==========
        public string? Notes { get; set; }
        public string? SpecialTerms { get; set; } // Special terms and conditions
        public Dictionary<string, string> CustomFields { get; set; } = new Dictionary<string, string>();

        // ========== Audit Fields (can be removed as DefaultProperty has similar) ==========
        // These are already in DefaultProperty, but kept for backward compatibility if needed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // ========== Notification Settings ==========
        public bool NotifyBeforeExpiry { get; set; } = true;
        public int ExpiryNotificationDays { get; set; } = 7; // Notify 7 days before expiry
        public bool NotifyOnPaymentFailure { get; set; } = true;
        public bool NotifyOnUsageLimitReached { get; set; } = true;
    }
}
