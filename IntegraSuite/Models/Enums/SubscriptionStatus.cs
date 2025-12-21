namespace IntegraSuite.Models.Enums
{
    /// <summary>
    /// Enum representing the status of a subscription
    /// </summary>
    public enum SubscriptionStatus
    {
        Active = 1,
        Expired = 2,
        Suspended = 3,
        Cancelled = 4,
        Trial = 5,
        PendingPayment = 6,
        PastDue = 7
    }
}

