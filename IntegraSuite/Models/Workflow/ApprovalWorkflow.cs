using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Workflow
{
    /// <summary>
    /// Approval Workflow - Workflow definition/template for approval processes
    /// </summary>
    public class ApprovalWorkflow : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string WorkflowName { get; set; } = null!; // e.g., "Purchase Order Approval", "Sales Order Approval"
        public string? Description { get; set; }
        public string WorkflowType { get; set; } = null!; // e.g., "PurchaseOrder", "SalesOrder", "LeaveRequest", "Expense"

        /// <summary>
        /// List of approval steps in sequence
        /// </summary>
        public List<WorkflowStep> Steps { get; set; } = new List<WorkflowStep>();

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        // CompanyId can be derived from Company context when creating workflow
        // Workflows can be company-specific or global templates
    }

    /// <summary>
    /// Individual step in an approval workflow
    /// </summary>
    public class WorkflowStep
    {
        public int StepNumber { get; set; } // Sequential step number
        public string StepName { get; set; } = null!; // e.g., "Manager Approval", "Finance Approval"
        public string? Description { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ApproverRoleId { get; set; } // Reference to role/user group (optional)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ApproverUserId { get; set; } // Reference to specific User (optional)

        public bool IsRequired { get; set; } = true; // Whether this step is mandatory
        public int? TimeoutHours { get; set; } // Hours before escalation (optional)
        public bool CanDelegate { get; set; } = false; // Whether approver can delegate
    }
}

