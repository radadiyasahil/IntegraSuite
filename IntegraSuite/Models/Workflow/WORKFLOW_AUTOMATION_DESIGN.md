# Workflow Automation Module Design

## Overview

This document explains the design decisions and business flow for the Workflow Automation module in IntegraSuite. This module handles approval workflows, notifications, and escalation rules for various business processes.

---

## Modules Included

1. **Approval Workflow** - Workflow definition/template for approval processes
2. **Workflow Instance** - Active workflow instance for a specific document/request
3. **Notification** - System notifications and alerts (OneSignal integration)

---

## Business Flow Explanation

### Standard Approval Workflow

```
1. Approval Workflow (Template Definition)
   ↓
2. Document Created (PurchaseOrder, SalesOrder, LeaveRequest, etc.)
   ↓
3. Workflow Instance Created (Active workflow for the document)
   ↓
4. Step-by-Step Approval Process
   ↓
5. Notifications Sent to Approvers
   ↓
6. Approval/Rejection Decision
   ↓
7. Workflow Completed
```

### Detailed Explanation

**1. Approval Workflow (Template)**
- **Purpose**: Define approval process structure
- **Created By**: System administrator
- **Contains**: List of approval steps with approvers
- **Reusable**: One workflow template can be used for multiple documents
- **Example**: "Purchase Order Approval" workflow with steps: Manager → Finance → Director

**2. Workflow Instance**
- **Purpose**: Active workflow for a specific document
- **Created**: Automatically when document requires approval
- **Links**: References WorkflowId (template) and ReferenceId (document)
- **Tracks**: Current step, approval history, status
- **Note**: `WorkflowType` can be derived from WorkflowId → ApprovalWorkflow

**3. Notification**
- **Purpose**: Alert users about approval requests and system events
- **Integration**: OneSignal for push notifications
- **Types**: ApprovalRequest, ApprovalResponse, SystemAlert, Reminder, Escalation
- **Status**: Unread, Read, Archived

---

## Design Decisions

### 1. Removed Redundant Fields

**WorkflowInstance Model** - Removed:
- `WorkflowType` - Can be derived from `WorkflowId` → ApprovalWorkflow

**Benefits**:
- ✅ Reduced data duplication
- ✅ Single source of truth (workflow template)
- ✅ Easier maintenance (change workflow type in one place)

### 2. Workflow Template vs Instance

**ApprovalWorkflow (Template)**:
- Defines the workflow structure
- Contains steps and approvers
- Reusable across multiple documents
- Company-specific or global

**WorkflowInstance (Active)**:
- One instance per document requiring approval
- Tracks current progress
- Stores approval history
- Links to specific document

**Benefits**:
- ✅ Separation of concerns (template vs execution)
- ✅ Reusable workflow definitions
- ✅ Complete audit trail per document

---

## Model Relationships

### Approval Workflow
- **CompanyId** - Can be derived from Company context (workflows can be company-specific or global)
- **Steps[]** - Contains workflow step definitions

### Workflow Instance
- **WorkflowId** → References `ApprovalWorkflow` collection
- **ReferenceId** → References the document (PurchaseOrder, SalesOrder, LeaveRequest, etc.)
- **InitiatedByUserId** → References `User` collection
- **StepApprovals[]** → Contains approval history for each step

### Notification
- **UserId** → References `User` collection (recipient)
- **ReferenceId** → References related document/workflow
- **CompanyId** - Can be derived from UserId → User

---

## Workflow Status

```csharp
public enum WorkflowStatus
{
    Pending = 1,        // Waiting for approval
    InProgress = 2,     // Currently being processed
    Approved = 3,       // Approved
    Rejected = 4,       // Rejected
    Cancelled = 5,      // Cancelled
    Completed = 6       // All steps completed
}
```

---

## Notification Types

```csharp
public enum NotificationType
{
    ApprovalRequest = 1,    // Request for approval
    ApprovalResponse = 2,    // Approval/rejection response
    SystemAlert = 3,        // System alerts
    Reminder = 4,           // Reminders
    Escalation = 5,         // Escalation notifications
    General = 6             // General notifications
}
```

---

## Notification Status

```csharp
public enum NotificationStatus
{
    Unread = 1,        // Not yet read
    Read = 2,          // Read by user
    Archived = 3       // Archived by user
}
```

---

## Workflow Step Structure

Each workflow step contains:
- **StepNumber** - Sequential step number
- **StepName** - Name of the step (e.g., "Manager Approval")
- **ApproverRoleId** - Role-based approver (optional)
- **ApproverUserId** - Specific user approver (optional)
- **IsRequired** - Whether step is mandatory
- **TimeoutHours** - Hours before escalation (optional)
- **CanDelegate** - Whether approver can delegate

---

## Common Workflow Patterns

### 1. Purchase Order Approval
```
Step 1: Department Manager Approval
Step 2: Finance Approval (if amount > threshold)
Step 3: Director Approval (if amount > higher threshold)
```

### 2. Sales Order Approval
```
Step 1: Sales Manager Approval
Step 2: Credit Check (if credit limit exceeded)
Step 3: Finance Approval
```

### 3. Leave Request Approval
```
Step 1: Direct Manager Approval
Step 2: HR Approval (if leave type requires)
```

---

## Integration with OneSignal

### Notification Fields
- **OneSignalNotificationId** - OneSignal notification ID
- **IsPushed** - Whether notification was pushed to OneSignal
- **PushedDate** - When notification was pushed

### Workflow
```
1. Workflow step requires approval
2. Notification created in database
3. Notification pushed to OneSignal
4. OneSignalNotificationId stored
5. User receives push notification
```

---

## Escalation Rules

Escalation can be implemented using:
- **TimeoutHours** - Time limit for each step
- **NotificationType.Escalation** - Escalation notifications
- **Metadata** - Additional escalation rules stored in metadata

---

## Key Design Principles

1. **Template-Based**: Workflow templates define structure, instances track execution
2. **Flexible Approvers**: Support both role-based and user-specific approvers
3. **Complete Audit Trail**: All approvals tracked in StepApprovals
4. **Notification Integration**: OneSignal for real-time alerts
5. **Multi-Document Support**: Works with PurchaseOrder, SalesOrder, LeaveRequest, etc.
6. **Escalation Support**: Timeout and escalation rules built-in

---

## Common Use Cases Supported

1. **Purchase Order Approval** - Multi-level approval for purchase orders
2. **Sales Order Approval** - Credit check and approval workflow
3. **Leave Request Approval** - Manager and HR approval
4. **Expense Approval** - Expense report approval
5. **Budget Approval** - Budget request approval
6. **Document Approval** - General document approval workflow

---

## Integration with Other Modules

### Purchase Module
- PurchaseOrder → Can trigger approval workflow
- WorkflowInstance → References PurchaseOrder

### Sales Module
- SalesOrder → Can trigger approval workflow
- WorkflowInstance → References SalesOrder

### HR Module
- LeaveRequest → Can trigger approval workflow
- WorkflowInstance → References LeaveRequest

---

## Files Reference

- `Models/Workflow/ApprovalWorkflow.cs` - Workflow template definition
- `Models/Workflow/WorkflowInstance.cs` - Active workflow instances
- `Models/Workflow/Notification.cs` - System notifications
- `Models/Core/Enums.cs` - Contains `WorkflowStatus`, `NotificationType`, `NotificationStatus` enums

---

## Future Considerations

- Conditional workflow steps (if-else logic)
- Parallel approval steps
- Workflow versioning
- Workflow analytics and reporting
- Email notifications in addition to push
- SMS notifications
- Workflow templates marketplace
- Custom workflow builder UI

---

*Last Updated: Optimized models by removing redundant WorkflowType field*

