namespace IntegraSuite.Models
{
    /// <summary>
    /// Pricing information for subscriptions
    /// </summary>
    public class PricingInformation
    {
        // Current subscription pricing
        public decimal MonthlyPrice { get; set; } // Current monthly subscription price
        public decimal AnnualPrice { get; set; } // Calculated annual price (for reference)
        public string Currency { get; set; } = "USD"; // ISO currency code (USD, EUR, INR, etc.)
        
        // One-time setup fees or add-ons
        public decimal SetupFee { get; set; }
        public decimal AdditionalFees { get; set; } // Any additional fees
        public decimal DiscountAmount { get; set; } // Discount applied
        public decimal DiscountPercentage { get; set; } // Discount percentage
        public decimal TotalAmount { get; set; } // Total amount paid/charged
    }
}

