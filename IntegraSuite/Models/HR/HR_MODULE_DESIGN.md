# HR Module Design

## Overview

This document explains the design decisions and business flow for the HR modules in IntegraSuite. These modules handle employee management, attendance tracking, leave management, payroll processing, and employee KPIs.

---

## Modules Included

1. **Attendance** - Employee attendance tracking (one record per day for all employees)
2. **Leave Request** - Employee leave requests and approvals
3. **Payroll** - Employee payroll processing
4. **Employee KPI** - Employee key performance indicators

---

## Business Flow Explanation

### Attendance Flow

```
1. Employee Checks In
   ↓
2. Attendance Record Created/Updated (for the day)
   ↓
3. Employee Checks Out
   ↓
4. Attendance Record Updated
   ↓
5. Status Calculated (Present/Absent)
```

### Leave Request Flow

```
1. Employee Submits Leave Request
   ↓
2. Leave Request Created (Status: Pending)
   ↓
3. Manager Approval (Status: Approved/Rejected)
   ↓
4. HR Approval (if required)
   ↓
5. Leave Request Processed
```

### Payroll Flow

```
1. Payroll Period Defined
   ↓
2. Attendance Data Aggregated
   ↓
3. Salary Calculations (Gross, Deductions, Net)
   ↓
4. Payroll Generated
   ↓
5. Payment Processed
```

---

## Design Decisions

### 1. Attendance Model Optimization

**Original Design**: One record per employee per day
**New Design**: One record per day containing all employee records

**Benefits**:
- ✅ Reduced collection size (one document per day vs N documents per day)
- ✅ Easier querying for daily attendance
- ✅ Better data organization
- ✅ Efficient bulk operations

**Structure**:
```csharp
Attendance (one per day)
  ├── AttendanceDate
  └── EmployeeRecords[] (list of employee attendance)
      ├── EmployeeId
      ├── CheckInTime
      ├── CheckOutTime
      ├── Status
      └── Remarks
```

### 2. Removed Redundant Fields

**All HR Models** - Removed:
- `CompanyId` - Can be derived from `EmployeeId` → Employee
- `PeriodId` - Can be derived from `EmployeeId` → Employee

**Payroll Model** - Removed:
- `NetSalary` - Can be calculated (GrossSalary - Deductions)

**Benefits**:
- ✅ Reduced data duplication
- ✅ Data consistency
- ✅ Easier maintenance

---

## Model Relationships

### Attendance
- **EmployeeRecords[].EmployeeId** → References `Employee` collection
- **CompanyId** - Can be derived from EmployeeRecords[].EmployeeId → Employee
- **PeriodId** - Can be derived from EmployeeRecords[].EmployeeId → Employee

### Leave Request
- **EmployeeId** → References `Employee` collection
- **ApprovedByUserId** → References `User` collection
- **CompanyId** - Can be derived from EmployeeId → Employee
- **PeriodId** - Can be derived from EmployeeId → Employee

### Payroll
- **EmployeeId** → References `Employee` collection
- **CompanyId** - Can be derived from EmployeeId → Employee
- **PeriodId** - Can be derived from EmployeeId → Employee

### Employee KPI
- **EmployeeId** → References `Employee` collection
- **EvaluatedByUserId** → References `User` collection
- **CompanyId** - Can be derived from EmployeeId → Employee
- **PeriodId** - Can be derived from EmployeeId → Employee

---

## Attendance Status

```csharp
public enum AttendanceStatus
{
    Present = 1,    // Employee is present
    Absent = 2      // Employee is absent
}
```

---

## Leave Types

```csharp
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
```

---

## Leave Status

```csharp
public enum LeaveStatus
{
    Pending = 1,      // Waiting for approval
    Approved = 2,     // Approved
    Rejected = 3,     // Rejected
    Cancelled = 4     // Cancelled
}
```

---

## Attendance Model Structure

### Daily Attendance Record
```csharp
Attendance {
    Id: "attendance_id",
    AttendanceDate: "2024-01-15",
    EmployeeRecords: [
        {
            EmployeeId: "emp_001",
            CheckInTime: "09:00",
            CheckOutTime: "18:00",
            Status: Present,
            Remarks: null
        },
        {
            EmployeeId: "emp_002",
            CheckInTime: null,
            CheckOutTime: null,
            Status: Absent,
            Remarks: "On leave"
        }
    ]
}
```

**Benefits**:
- One document per day (efficient)
- All employees in one place (easy querying)
- Bulk operations supported

---

## Payroll Calculation

### Fields
- **GrossSalary** - Total salary before deductions
- **Deductions** - Total deductions
- **NetSalary** - Calculated as (GrossSalary - Deductions)

### Payment Methods
```csharp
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
```

---

## Employee KPI Structure

### Fields
- **KPIName** - Name of KPI (e.g., "Sales Target", "Attendance")
- **TargetValue** - Target value
- **ActualValue** - Actual achieved value
- **EvaluationDate** - Date of evaluation
- **Remarks** - Evaluation remarks

### Use Cases
- Performance reviews
- Goal tracking
- Employee assessments
- Bonus calculations

---

## Integration with Other Modules

### Workflow Module
- **Leave Request** → Can trigger approval workflow
- **WorkflowInstance** → References LeaveRequest

### Finance Module
- **Payroll** → Can create Payment Voucher
- **VoucherEntry** → References Payroll

### Attendance Module
- **Attendance** → Used for payroll calculations
- **Payroll** → Aggregates attendance data

---

## Key Design Principles

1. **Optimized Attendance**: One document per day for efficiency
2. **Data Derivation**: CompanyId and PeriodId derived from Employee
3. **Calculated Fields**: NetSalary calculated, not stored
4. **Complete Audit Trail**: All HR actions tracked
5. **Workflow Integration**: Leave requests support approval workflows
6. **Multi-Tenancy**: All models support company isolation

---

## Common Use Cases Supported

1. **Daily Attendance Tracking** - Check-in/check-out for all employees
2. **Leave Management** - Leave requests with approval workflow
3. **Payroll Processing** - Monthly/periodic payroll generation
4. **Performance Management** - Employee KPI tracking
5. **Attendance Reports** - Daily, monthly, yearly attendance reports
6. **Leave Balance** - Track leave balances per employee

---

## Files Reference

- `Models/HR/Attendance.cs` - Attendance tracking (one per day)
- `Models/HR/LeaveRequest.cs` - Leave request management
- `Models/HR/Payroll.cs` - Payroll processing
- `Models/HR/EmployeeKPI.cs` - Employee performance indicators
- `Models/Core/Enums.cs` - Contains `AttendanceStatus`, `LeaveType`, `LeaveStatus` enums

---

## Future Considerations

- Biometric integration for attendance
- GPS-based attendance tracking
- Shift management
- Overtime calculation
- Leave balance automation
- Payroll automation
- Tax calculation
- Benefits management
- Performance review workflows
- Employee self-service portal

---

*Last Updated: Optimized Attendance model and removed redundant fields*

