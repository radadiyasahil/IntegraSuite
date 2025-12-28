using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Workflow
{
    /// <summary>
    /// Workflow Instance - Active workflow instance for a specific document/request
    /// </summary>
    public class WorkflowInstance : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonRepresentation(BsonType.ObjectId)]
        public string WorkflowId { get; set; } = null!; // Reference to ApprovalWorkflow collection
        // WorkflowType can be derived from WorkflowId -> ApprovalWorkflow

        [BsonRepresentation(BsonType.ObjectId)]
        public string ReferenceId { get; set; } = null!; // Reference to the document (PurchaseOrder, SalesOrder, etc.)

        public WorkflowStatus Status { get; set; } = WorkflowStatus.Pending;
        public int CurrentStepNumber { get; set; } = 1; // Current step in the workflow

        /// <summary>
        /// List of step approvals/completions
        /// </summary>
        public List<WorkflowStepApproval> StepApprovals { get; set; } = new List<WorkflowStepApproval>();

        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? InitiatedByUserId { get; set; } // Reference to User collection

        public string? Comments { get; set; } // Overall workflow comments

        // CompanyId can be derived from ReferenceId -> Document (PurchaseOrder, SalesOrder, etc.)
    }

    /// <summary>
    /// Approval record for a specific workflow step
    /// </summary>
    public class WorkflowStepApproval
    {
        public int StepNumber { get; set; }
        public string StepName { get; set; } = null!;

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ApproverUserId { get; set; } // Reference to User collection

        public WorkflowStatus Status { get; set; } = WorkflowStatus.Pending;
        public DateTime? ApprovedDate { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string? Comments { get; set; } // Approval/rejection comments
        public string? RejectionReason { get; set; }
    }
}

