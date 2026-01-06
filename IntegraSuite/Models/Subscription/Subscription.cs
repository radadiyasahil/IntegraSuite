using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Subscription
{
    /// <summary>
    /// Subscription model representing an enterprise subscription to IntegraSuite
    /// </summary>
    public class Subscription : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // ========== Tenant Reference ==========
        [BsonRepresentation(BsonType.ObjectId)]
        public string CompanyId { get; set; } // Reference to Company collection (each customer has their own subscription)
        
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } // Reference to User collection - user who owns/created this subscription (stored at register time)

        // ========== Plan Information ==========
        public SubscriptionPlan PlanType { get; set; }
        public string PlanName { get; set; }
        
        // Reference to plan configuration (optional, can be used to fetch plan details)
        [BsonRepresentation(BsonType.ObjectId)]
        public string? PlanConfigurationId { get; set; } // References SubscriptionPlanConfiguration (global template)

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
        public PaymentInformation PaymentInfo { get; set; } = new PaymentInformation();

        // ========== Notes & Additional Information ==========
        public string? Notes { get; set; }
        public string? SpecialTerms { get; set; } // Special terms and conditions
        public Dictionary<string, string> CustomFields { get; set; } = new Dictionary<string, string>();

        // ========== Notification Settings ==========
        public NotificationSettings NotificationSettings { get; set; } = new NotificationSettings();
    }

    public class PaymentInformation
    {
        // Subscription taker/contact person information
        public string? SubscriptionTakerName { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? ContactAddress { get; set; }

        // Payment details
        public string? PaymentReference { get; set; }
        public string? PaymentMethod { get; set; } // Credit Card, Bank Transfer, etc.
        public string? PaymentProvider { get; set; } // Stripe, PayPal, Razorpay, etc.
        public string? TransactionId { get; set; }
        public string? InvoiceNumber { get; set; }

        // Payment status
        public bool IsPaid { get; set; }
        public DateTime? PaymentDate { get; set; }
    }

    public class NotificationSettings
    {
        public bool NotifyBeforeExpiry { get; set; } = true;
        public int ExpiryNotificationDays { get; set; } = 7; // Notify 7 days before expiry
        public bool NotifyOnPaymentFailure { get; set; } = true;
        public bool NotifyOnUsageLimitReached { get; set; } = true;
    }

    public class PricingInformation
    {
        // Current subscription pricing
        public decimal MonthlyPrice { get; set; } // Current monthly subscription price
        public decimal AnnualPrice { get; set; } // Calculated annual price (for reference)

        // One-time setup fees or add-ons
        public decimal SetupFee { get; set; }
        public decimal AdditionalFees { get; set; } // Any additional fees
        public decimal DiscountAmount { get; set; } // Discount applied
        public decimal DiscountPercentage { get; set; } // Discount percentage
        public decimal TotalAmount { get; set; } // Total amount paid/charged
    }
}
