namespace IntegraSuite.Models.Subscription
{
    public class SubscriptionRequest
    {
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public SubscriptionPlan? PlanType { get; set; }
        public string? PlanName { get; set; }
        public string? PlanConfigurationId { get; set; }
        public List<string>? EnabledModuleIds { get; set; }
        public int? MaxDivisions { get; set; }
        public int? MaxUsers { get; set; }
        public BillingCycle? BillingCycle { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? AutoRenewal { get; set; }
        public bool? IsTrial { get; set; }
        public int? TrialDays { get; set; }
        public SubscriptionStatus? Status { get; set; }
        public PricingInformation? Pricing { get; set; }
        public PaymentInformation? PaymentInfo { get; set; }
        public string? Notes { get; set; }
        public string? CancellationReason { get; set; }
    }

    public class SubscriptionResponse
    {
        public string Id { get; set; }
        public string CompanyId { get; set; }
        public string UserId { get; set; }
        public SubscriptionPlan PlanType { get; set; }
        public string PlanName { get; set; }
        public string? PlanConfigurationId { get; set; }
        public List<string> EnabledModuleIds { get; set; } = new List<string>();
        public int MaxDivisions { get; set; }
        public int MaxUsers { get; set; }
        public BillingCycle BillingCycle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? NextBillingDate { get; set; }
        public bool AutoRenewal { get; set; }
        public bool IsTrial { get; set; }
        public SubscriptionStatus Status { get; set; }
        public PricingInformation Pricing { get; set; } = new PricingInformation();
        public PaymentInformation PaymentInfo { get; set; } = new PaymentInformation();
    }

    public class SubscriptionListResponse
    {
        public string Id { get; set; }
        public string CompanyId { get; set; }
        public string PlanName { get; set; }
        public SubscriptionPlan PlanType { get; set; }
        public SubscriptionStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyPrice { get; set; }
    }
}

