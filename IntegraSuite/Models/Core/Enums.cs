namespace IntegraSuite.Models
{
    /// <summary>
    /// Enum representing all available modules in IntegraSuite
    /// </summary>
    public enum ModuleType
    {
        Subscription = 1,
        Users = 2,
        Divisions = 3,
        Periods = 4,
        Products = 5,
        Purchases = 6,
        Sales = 7,
        Stock = 8,
        Production = 9,
        Employees = 10,
        Payroll = 11,
        Invoices = 12,
        AuditLogs = 13
    }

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

    /// <summary>
    /// Enum representing available subscription plans
    /// </summary>
    public enum SubscriptionPlan
    {
        Basic = 1,
        Professional = 2,
        Enterprise = 3,
        Custom = 4
    }

    /// <summary>
    /// Enum representing billing cycle options
    /// </summary>
    public enum BillingCycle
    {
        Monthly = 1,
        Quarterly = 3,
        SemiAnnually = 6,
        Annually = 12,
        Custom = 0
    }

    /// <summary>
    /// Enum representing user roles in the system
    /// </summary>
    public enum UserRole
    {
        SuperAdmin = 1,
        Admin = 2,
        Manager = 3,
        Employee = 4,
        User = 5
    }

    /// <summary>
    /// Enum representing user account status
    /// </summary>
    public enum UserStatus
    {
        Active = 1,
        Inactive = 2,
        Suspended = 3,
        Locked = 4,
        PendingVerification = 5
    }

    /// <summary>
    /// Enum representing period status
    /// </summary>
    public enum PeriodStatus
    {
        Running = 1,
        RolledOut = 2,
        Planning = 3
    }

    /// <summary>
    /// Enum representing employee designations
    /// </summary>
    public enum Designation
    {
        CEO = 1,
        Director = 2,
        Manager = 3,
        AssistantManager = 4,
        SeniorExecutive = 5,
        Executive = 6,
        Assistant = 7,
        Intern = 8,
        Other = 9
    }

    /// <summary>
    /// Enum representing purchase order status (covers request → approval → order lifecycle)
    /// </summary>
    public enum PurchaseOrderStatus
    {
        Draft = 1,
        Pending = 2,
        Approved = 3,
        Sent = 4,
        PartiallyReceived = 5,
        Completed = 6,
        Cancelled = 7
    }

    /// <summary>
    /// Enum representing stock movement type
    /// </summary>
    public enum StockMovementType
    {
        In = 1,
        Out = 2,
        Transfer = 3,
        Adjustment = 4
    }

    /// <summary>
    /// Enum representing sales order status (covers request → approval → order lifecycle)
    /// </summary>
    public enum SalesOrderStatus
    {
        Draft = 1,
        Pending = 2,
        Approved = 3,
        Sent = 4,
        PartiallyDelivered = 5,
        Completed = 6,
        Cancelled = 7
    }

    /// <summary>
    /// Enum representing payment methods
    /// </summary>
    public enum PaymentMethod
    {
        Cash = 1,
        BankTransfer = 2,
        Cheque = 3,
        CreditCard = 4,
        DebitCard = 5,
        UPI = 6,
        OnlinePayment = 7,
        Credit = 8,
        Other = 9
    }

    /// <summary>
    /// Enum representing attendance status
    /// </summary>
    public enum AttendanceStatus
    {
        Present = 1,
        Absent = 2,
      
    }

    /// <summary>
    /// Enum representing leave types
    /// </summary>
    public enum LeaveType
    {
        SickLeave = 1,
        CasualLeave = 2,
        AnnualLeave = 3,
        CompensatoryLeave = 4,
        MaternityLeave = 5,
        PaternityLeave = 6,
        EmergencyLeave = 7,
        Other = 9
    }

    /// <summary>
    /// Enum representing leave request status
    /// </summary>
    public enum LeaveStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Cancelled = 4
    }

    /// <summary>
    /// Enum representing account types in Chart of Accounts
    /// </summary>
    public enum AccountType
    {
        Asset = 1,
        Liability = 2,
        Equity = 3,
        Revenue = 4,
        Expense = 5
    }

    /// <summary>
    /// Enum representing voucher types
    /// </summary>
    public enum VoucherType
    {
        Journal = 1,
        Payment = 2,
        Receipt = 3,
        Contra = 4,
        Sales = 5,
        Purchase = 6
    }

    /// <summary>
    /// Enum representing workflow instance status
    /// </summary>
    public enum WorkflowStatus
    {
        Pending = 1,
        InProgress = 2,
        Approved = 3,
        Rejected = 4,
        Cancelled = 5,
        Completed = 6
    }

    /// <summary>
    /// Enum representing notification status
    /// </summary>
    public enum NotificationStatus
    {
        Unread = 1,
        Read = 2,
        Archived = 3
    }

    /// <summary>
    /// Enum representing notification types
    /// </summary>
    public enum NotificationType
    {
        ApprovalRequest = 1,
        ApprovalResponse = 2,
        SystemAlert = 3,
        Reminder = 4,
        Escalation = 5,
        General = 6
    }

    /// <summary>
    /// Enum representing document types
    /// </summary>
    public enum DocumentType
    {
        Invoice = 1,
        PurchaseOrder = 2,
        SalesOrder = 3,
        Receipt = 4,
        Contract = 5,
        Certificate = 6,
        Other = 7
    }

    /// <summary>
    /// Enum representing audit action types
    /// </summary>
    public enum AuditActionType
    {
        Create = 1,
        Update = 2,
        Delete = 3,
        View = 4,
        Login = 5,
        Logout = 6,
        Approve = 7,
        Reject = 8,
        Export = 9,
        Import = 10
    }

    /// <summary>
    /// Enum representing production order status
    /// </summary>
    public enum ProductionOrderStatus
    {
        Draft = 1,
        Planned = 2,
        InProgress = 3,
        Completed = 4,
        Cancelled = 5
    }

    /// <summary>
    /// Enum representing lead status
    /// </summary>
    public enum LeadStatus
    {
        New = 1,
        Contacted = 2,
        Qualified = 3,
        Converted = 4,
        Lost = 5
    }

    /// <summary>
    /// Enum representing lead source
    /// </summary>
    public enum LeadSource
    {
        Website = 1,
        Referral = 2,
        Advertisement = 3,
        ColdCall = 4,
        Email = 5,
        SocialMedia = 6,
        TradeShow = 7,
        Other = 8
    }

    /// <summary>
    /// Enum representing ticket status
    /// </summary>
    public enum TicketStatus
    {
        Open = 1,
        InProgress = 2,
        Resolved = 3,
        Closed = 4,
        Cancelled = 5
    }

    /// <summary>
    /// Enum representing ticket priority
    /// </summary>
    public enum TicketPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    /// <summary>
    /// Enum representing project status
    /// </summary>
    public enum ProjectStatus
    {
        Planning = 1,
        InProgress = 2,
        OnHold = 3,
        Completed = 4,
        Cancelled = 5
    }

    /// <summary>
    /// Enum representing CRM activity type
    /// </summary>
    public enum CRMActivityType
    {
        Call = 1,
        Email = 2,
        Meeting = 3,
        Task = 4,
        Note = 5,
        FollowUp = 6
    }
}

