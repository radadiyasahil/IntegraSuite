# System Utilities Module Design

## Overview

This document explains the design decisions and business flow for the System Utilities modules in IntegraSuite. These modules handle audit logging, activity tracking, and system monitoring for compliance and security.

---

## Modules Included

1. **Audit Log** - System audit trail for compliance and tracking
2. **Activity Log** - User activity tracking and monitoring

---

## Business Flow Explanation

### Audit Log Flow

```
1. User Action Performed (Create, Update, Delete, etc.)
   ↓
2. Audit Log Entry Created
   ↓
3. Old/New Values Captured (for updates)
   ↓
4. Audit Log Stored
   ↓
5. Available for Compliance Reporting
```

### Activity Log Flow

```
1. User Activity (Login, View, Export, Search, etc.)
   ↓
2. Activity Log Entry Created
   ↓
3. Metadata Captured (IP, UserAgent, SessionId, etc.)
   ↓
4. Activity Log Stored
   ↓
5. Available for Analytics and Monitoring
```

---

## Design Decisions

### 1. Removed Redundant Fields

**AuditLog Model** - Removed:
- `UserName` - Can be derived from `UserId` → User
- `UserEmail` - Can be derived from `UserId` → User
- `CompanyId` - Can be derived from `EntityId` → Entity

**ActivityLog Model** - Removed:
- `UserName` - Can be derived from `UserId` → User
- `UserEmail` - Can be derived from `UserId` → User

**Benefits**:
- ✅ Reduced storage overhead
- ✅ Data consistency (user info always current)
- ✅ No synchronization issues

### 2. Audit vs Activity Logs

**Audit Log**:
- **Purpose**: Compliance and change tracking
- **Focus**: What changed (entity modifications)
- **Captures**: Old values, new values, action type
- **Use Cases**: Compliance, audit trails, change history

**Activity Log**:
- **Purpose**: User behavior and system monitoring
- **Focus**: What user did (actions performed)
- **Captures**: Activity type, module, page, metadata
- **Use Cases**: Analytics, security monitoring, user behavior

---

## Model Relationships

### Audit Log
- **EntityId** → References the entity that was modified (PurchaseOrder, SalesOrder, Employee, etc.)
- **EntityType** → Type of entity (string: "PurchaseOrder", "SalesOrder", etc.)
- **UserId** → References `User` collection (who performed the action)
- **CompanyId** - Can be derived from EntityId → Entity

### Activity Log
- **UserId** → References `User` collection
- **ReferenceId** → References related entity (optional)
- **ReferenceType** → Type of reference (optional)
- **CompanyId** - Can be derived from UserId → User

---

## Audit Action Types

```csharp
public enum AuditActionType
{
    Create = 1,        // Entity created
    Update = 2,        // Entity updated
    Delete = 3,        // Entity deleted
    View = 4,          // Entity viewed
    Login = 5,         // User login
    Logout = 6,        // User logout
    Approve = 7,       // Entity approved
    Reject = 8,        // Entity rejected
    Export = 9,        // Data exported
    Import = 10        // Data imported
}
```

---

## Audit Log Fields

### Core Fields
- **ActionType** - Type of action performed
- **EntityType** - Type of entity (e.g., "PurchaseOrder")
- **EntityId** - ID of the entity
- **UserId** - Who performed the action
- **ActionDate** - When action was performed

### Change Tracking
- **OldValues** - JSON string of old values (for updates)
- **NewValues** - JSON string of new values (for updates)
- **Description** - Action description

### Security Fields
- **IpAddress** - IP address of the user
- **UserAgent** - Browser/client information

### Metadata
- **Metadata** - Additional metadata (Dictionary<string, string>)

---

## Activity Log Fields

### Core Fields
- **UserId** - Who performed the activity
- **ActivityType** - Type of activity (e.g., "Login", "ViewReport")
- **ActivityDate** - When activity was performed

### Context Fields
- **Module** - Module name (e.g., "Sales", "Purchase", "HR")
- **Page** - Page/route accessed
- **Action** - Specific action performed

### Security Fields
- **IpAddress** - IP address of the user
- **UserAgent** - Browser/client information
- **SessionId** - Session identifier

### Reference Fields
- **ReferenceId** - Related entity (optional)
- **ReferenceType** - Type of reference (optional)

### Metadata
- **Metadata** - Additional metadata (search terms, filters, etc.)

---

## Common Use Cases

### Audit Log Use Cases

1. **Change Tracking**
   - Track all changes to Purchase Orders
   - Track all changes to Employee records
   - Track all changes to Financial data

2. **Compliance**
   - SOX compliance (financial data changes)
   - GDPR compliance (data access tracking)
   - Industry-specific compliance requirements

3. **Security**
   - Track unauthorized access attempts
   - Track data exports
   - Track sensitive data access

4. **Troubleshooting**
   - Identify who changed what and when
   - Revert changes if needed
   - Investigate data discrepancies

### Activity Log Use Cases

1. **User Behavior Analytics**
   - Most accessed pages
   - Most used features
   - User engagement metrics

2. **Security Monitoring**
   - Unusual login patterns
   - Suspicious activity detection
   - Access pattern analysis

3. **Performance Monitoring**
   - Most accessed reports
   - System usage patterns
   - Resource usage tracking

4. **User Support**
   - Track user actions for support tickets
   - Identify user issues
   - Improve user experience

---

## Integration with Other Modules

### All Modules
- **Audit Log** - Automatically created on Create/Update/Delete
- **Activity Log** - Created on user actions (View, Export, etc.)

### Workflow Module
- **Audit Log** - Track workflow approvals/rejections
- **Activity Log** - Track workflow interactions

### Document Module
- **Audit Log** - Track document uploads/deletes
- **Activity Log** - Track document views/downloads

---

## Data Retention

### Considerations
- **Audit Logs** - Typically retained for compliance periods (7+ years)
- **Activity Logs** - Typically retained for shorter periods (1-2 years)
- **Archival** - Old logs can be archived to cold storage
- **Deletion** - Logs should not be deleted (compliance requirement)

### Implementation
- Can be implemented at application/service layer
- MongoDB TTL indexes for automatic archival
- Separate collections for archived logs

---

## Performance Considerations

### Indexing
- **Audit Log**: Index on EntityId, EntityType, UserId, ActionDate
- **Activity Log**: Index on UserId, ActivityDate, Module

### Partitioning
- Consider partitioning by date for large volumes
- Separate collections per month/year for very high volumes

### Query Optimization
- Use date ranges for queries
- Filter by EntityType/Module for faster queries
- Aggregate queries for analytics

---

## Key Design Principles

1. **Complete Audit Trail**: All changes tracked with old/new values
2. **Security Tracking**: IP, UserAgent, SessionId for security
3. **Compliance Ready**: Structured for compliance reporting
4. **Performance Optimized**: Indexed for fast queries
5. **Extensible**: Metadata field for additional data
6. **Non-Deletable**: Logs should not be deleted (compliance)

---

## Files Reference

- `Models/System/AuditLog.cs` - Audit log model
- `Models/System/ActivityLog.cs` - Activity log model
- `Models/Core/Enums.cs` - Contains `AuditActionType` enum

---

## Future Considerations

- Real-time alerting on suspicious activities
- Machine learning for anomaly detection
- Log aggregation and analysis tools
- Integration with SIEM systems
- Automated compliance reporting
- Log retention policies
- Log compression and archival
- Integration with external audit systems

---

*Last Updated: Optimized models by removing redundant UserName, UserEmail, and CompanyId fields*

