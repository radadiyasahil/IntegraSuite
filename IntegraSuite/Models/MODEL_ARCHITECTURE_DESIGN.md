# IntegraSuite Model Architecture Design

## Overview

This document provides a comprehensive overview of the IntegraSuite model architecture, design principles, and data optimization strategies.

---

## Architecture Principles

### 1. Data Normalization
- **Derived Fields**: Remove fields that can be calculated or derived from relationships
- **Single Source of Truth**: Store data once, derive when needed
- **Relationship-Based**: Use references instead of duplicating data

### 2. Performance Optimization
- **Calculated Fields**: Remove stored balances, calculate on-demand
- **Indexed References**: Use ObjectId references for fast lookups
- **Denormalization**: Strategic denormalization for read performance (e.g., Ledger)

### 3. Multi-Tenancy
- **Company Isolation**: All tenant data isolated by CompanyId
- **Period Management**: Financial periods for data organization
- **Derived CompanyId**: Remove redundant CompanyId where derivable

### 4. Audit & Compliance
- **Complete Audit Trail**: All changes tracked in AuditLog
- **Activity Tracking**: User activities tracked in ActivityLog
- **Non-Deletable Logs**: Logs preserved for compliance

---

## Model Categories

### 1. Core Models
- **Company** - Tenant/company master
- **User** - User accounts
- **Division** - Branches/divisions
- **Period** - Financial periods
- **Module** - System modules

### 2. Master Data Models
- **Product** - Product master
- **Supplier** - Supplier master
- **Customer** - Customer master
- **Employee** - Employee master
- **Category, Unit, Tax, Department** - Supporting master data

### 3. Transaction Models

#### Procurement
- **PurchaseOrder** - Purchase orders
- **GoodsReceiptNote** - Goods receipt
- **SupplierBill** - Supplier bills

#### Sales
- **SalesOrder** - Sales orders (includes invoice & delivery info)
- **PaymentCollection** - Customer payments
- **CustomerReturn** - Customer returns

#### Inventory
- **StockLedger** - Stock transaction ledger
- **StockTransfer** - Inter-division transfers
- **StockAdjustment** - Stock adjustments

#### Finance
- **ChartOfAccount** - Chart of accounts
- **VoucherEntry** - Accounting vouchers
- **Ledger** - Account ledger (derived from VoucherEntry)
- **BankCashRegister** - Bank/cash transactions

#### HR
- **Attendance** - Daily attendance (one per day)
- **LeaveRequest** - Leave requests
- **Payroll** - Payroll processing
- **EmployeeKPI** - Employee KPIs

### 4. Workflow Models
- **ApprovalWorkflow** - Workflow templates
- **WorkflowInstance** - Active workflows
- **Notification** - System notifications

### 5. Document Models
- **Document** - Document metadata

### 6. System Models
- **AuditLog** - Audit trail
- **ActivityLog** - Activity tracking

---

## Data Derivation Strategy

### CompanyId Derivation

**Stored (Master Data)**:
- Company, User, Division, Product, Supplier, Customer, Employee, etc.

**Derived (Transaction Data)**:
- PurchaseOrder → From SupplierId → Supplier
- SalesOrder → From CustomerId → Customer
- Attendance → From EmployeeRecords[].EmployeeId → Employee
- LeaveRequest → From EmployeeId → Employee
- Payroll → From EmployeeId → Employee

### PeriodId Derivation

**Stored (Master Data)**:
- Product, Supplier, Customer, Employee (current period)

**Derived (Transaction Data)**:
- Most transactions → From Company's CurrentPeriodId or calculated from date
- VoucherEntry → Calculated from VoucherDate
- Ledger → Calculated from TransactionDate

### Balance Calculations

**Removed Stored Balances**:
- ChartOfAccount.CurrentBalance → Calculated from Ledger
- Ledger.Balance → Calculated from previous entries
- BankCashRegister.BalanceAfterTransaction → Calculated from previous transactions
- StockLedger.BalanceQuantity → Calculated from previous entries

**Benefits**:
- ✅ Always accurate (no sync issues)
- ✅ Reduced storage
- ✅ Single source of truth

---

## Redundancy Removal Summary

### Removed Fields

#### Finance Models
- **Ledger**: VoucherNumber, VoucherType, ReferenceNumber, Balance
- **ChartOfAccount**: CurrentBalance
- **BankCashRegister**: BalanceAfterTransaction

#### Inventory Models
- **StockLedger**: BalanceQuantity

#### HR Models
- **Payroll**: NetSalary (calculated)
- **All HR**: CompanyId, PeriodId (derived from EmployeeId)

#### System Models
- **AuditLog**: UserName, UserEmail, CompanyId
- **ActivityLog**: UserName, UserEmail

#### Workflow Models
- **WorkflowInstance**: WorkflowType (derived from WorkflowId)

#### Procurement/Sales Models
- **All**: CompanyId, PeriodId (derived from SupplierId/CustomerId)

---

## Model Relationships

### Reference Pattern
```csharp
[BsonRepresentation(BsonType.ObjectId)]
public string EntityId { get; set; } // Reference to Entity collection
```

### Derivation Pattern
```csharp
// CompanyId can be derived from EntityId → Entity
// PeriodId can be derived from Company's CurrentPeriodId or calculated from date
```

---

## Collection Organization

### Global Collections
- Module
- SubscriptionPlanConfiguration
- Period (templates)

### Tenant Collections
- Company
- Subscription
- User
- Division
- All Master Data
- All Transaction Data

---

## Design Patterns

### 1. One-to-Many Embedded
**Example**: Attendance with EmployeeRecords[]
- One document per day
- List of employee records embedded
- Efficient for daily queries

### 2. Reference Pattern
**Example**: PurchaseOrder → SupplierId → Supplier
- Use references for relationships
- Derive CompanyId from referenced entity

### 3. Calculated Fields
**Example**: NetSalary = GrossSalary - Deductions
- Calculate on-demand
- Don't store calculated values

### 4. Audit Trail
**Example**: AuditLog tracks all changes
- Separate collection for audit
- Non-deletable logs

---

## Performance Considerations

### Indexing Strategy
- Index on CompanyId (for tenant isolation)
- Index on PeriodId (for period filtering)
- Index on EntityId (for references)
- Index on dates (for time-based queries)

### Query Optimization
- Use references for joins
- Calculate balances on-demand
- Cache frequently accessed data
- Partition large collections by date

---

## Security & Compliance

### Audit Requirements
- All Create/Update/Delete operations logged
- Old/New values captured
- User, IP, timestamp tracked

### Data Isolation
- CompanyId for tenant isolation
- User-based access control
- Secure document storage

---

## Files Reference

### Core Models
- `Models/Core/Company.cs`
- `Models/Core/User.cs`
- `Models/Core/Division.cs`
- `Models/Core/Period.cs`
- `Models/Core/Module.cs`

### Master Data
- `Models/Master/Product.cs`
- `Models/Master/Supplier.cs`
- `Models/Master/Customer.cs`
- `Models/Master/Employee.cs`

### Transaction Models
- `Models/Procurement/*.cs`
- `Models/Sales/*.cs`
- `Models/Inventory/*.cs`
- `Models/Finance/*.cs`
- `Models/HR/*.cs`

### System Models
- `Models/Workflow/*.cs`
- `Models/Document/*.cs`
- `Models/System/*.cs`

### Documentation
- `Models/Procurement/PROCUREMENT_INVENTORY_DESIGN.md`
- `Models/Sales/SALES_DESIGN.md`
- `Models/Subscription/SUBSCRIPTION_DESIGN.md`
- `Models/Finance/FINANCE_ACCOUNTING_DESIGN.md`
- `Models/Workflow/WORKFLOW_AUTOMATION_DESIGN.md`
- `Models/Document/DOCUMENT_MANAGEMENT_DESIGN.md`
- `Models/System/SYSTEM_UTILITIES_DESIGN.md`
- `Models/HR/HR_MODULE_DESIGN.md`

---

## Best Practices

1. **Always derive CompanyId/PeriodId** when possible from relationships
2. **Calculate balances** instead of storing them
3. **Use references** for relationships, not embedded data
4. **Track all changes** in AuditLog
5. **Optimize for queries** with proper indexing
6. **Document design decisions** in .md files

---

## Future Enhancements

- GraphQL API for flexible queries
- Real-time data synchronization
- Advanced analytics and reporting
- Machine learning for predictions
- API rate limiting and caching
- Multi-currency support
- Multi-language support

---

*Last Updated: Comprehensive model architecture documentation*

