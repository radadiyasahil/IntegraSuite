# Finance & Accounting Module Design

## Overview

This document explains the design decisions and business flow for the Finance & Accounting modules in IntegraSuite. These modules handle complete accounting operations including chart of accounts, voucher entries, ledger management, and bank/cash register.

---

## Modules Included

1. **Chart of Accounts** - Master data for accounting accounts
2. **Voucher Entry** - Accounting voucher/transaction entries
3. **Ledger** - Account ledger entries (derived from VoucherEntry for performance)
4. **Bank & Cash Register** - Bank and cash account transactions

---

## Business Flow Explanation

### Standard Accounting Flow

```
1. Chart of Accounts (Master Setup)
   ↓
2. Voucher Entry (Transaction Entry)
   ↓
3. Ledger (Auto-generated from VoucherEntry)
   ↓
4. Reports (Trial Balance, P&L, Balance Sheet)
```

### Detailed Explanation

**1. Chart of Accounts**
- **Purpose**: Master data defining all accounting accounts
- **Structure**: Hierarchical (parent-child relationships)
- **Account Types**: Asset, Liability, Equity, Revenue, Expense
- **Key Fields**: AccountCode, AccountName, AccountType, OpeningBalance
- **Note**: `CurrentBalance` is calculated from Ledger entries, not stored

**2. Voucher Entry**
- **Purpose**: Record accounting transactions (double-entry bookkeeping)
- **Types**: Journal, Payment, Receipt, Contra, Sales, Purchase
- **Structure**: Contains multiple line items (debit and credit entries)
- **Validation**: Total debits must equal total credits
- **Posting**: When posted, creates Ledger entries automatically

**3. Ledger**
- **Purpose**: Account-wise transaction history (stored for performance)
- **Generation**: Auto-created when VoucherEntry is posted
- **Note**: Can be derived from VoucherEntry, but stored for query performance
- **Balance Calculation**: Running balance calculated from previous entries

**4. Bank & Cash Register**
- **Purpose**: Track bank and cash account transactions
- **Integration**: Can be linked to VoucherEntry or created independently
- **Balance**: Running balance calculated from previous transactions

---

## Design Decisions

### 1. Removed Redundant Fields

**Ledger Model** - Removed:
- `VoucherNumber` - Can be derived from `VoucherEntryId`
- `VoucherType` - Can be derived from `VoucherEntryId`
- `ReferenceNumber` - Can be derived from `VoucherEntryId`
- `Balance` - Running balance calculated from previous entries

**ChartOfAccount Model** - Removed:
- `CurrentBalance` - Calculated from Ledger entries (OpeningBalance + sum of transactions)

**BankCashRegister Model** - Removed:
- `BalanceAfterTransaction` - Calculated as running balance from previous transactions

**Benefits**:
- ✅ Reduced storage overhead
- ✅ Data consistency (balances always accurate)
- ✅ No synchronization issues

### 2. CompanyId and PeriodId Derivation

**ChartOfAccount**:
- `CompanyId` - Stored (master data, company-specific)
- `PeriodId` - Derived from Company's CurrentPeriodId or calculated from dates

**VoucherEntry**:
- `CompanyId` - Can be derived from LineItems[0].AccountId → ChartOfAccount
- `PeriodId` - Can be calculated from VoucherDate

**Ledger**:
- `CompanyId` - Derived from AccountId → ChartOfAccount
- `PeriodId` - Calculated from TransactionDate

**BankCashRegister**:
- `CompanyId` - Derived from AccountId → ChartOfAccount
- `PeriodId` - Calculated from TransactionDate

---

## Model Relationships

### Chart of Accounts
- **ParentAccountId** → References `ChartOfAccount` (for hierarchical structure)
- **CompanyId** → References `Company` collection

### Voucher Entry
- **LineItems[].AccountId** → References `ChartOfAccount` collection
- **LineItems[].ReferenceId** → References source document (PurchaseOrder, SalesOrder, etc.)
- **CreatedByUserId** → References `User` collection
- **ApprovedByUserId** → References `User` collection

### Ledger
- **AccountId** → References `ChartOfAccount` collection
- **VoucherEntryId** → References `VoucherEntry` collection
- **ReferenceId** → References source document (optional)

### Bank & Cash Register
- **AccountId** → References `ChartOfAccount` collection (Bank/Cash account)
- **VoucherEntryId** → References `VoucherEntry` collection (if created from voucher)
- **ReferenceId** → References source document (PaymentCollection, SupplierBill, etc.)

---

## Voucher Types

```csharp
public enum VoucherType
{
    Journal = 1,      // General journal entries
    Payment = 2,      // Payment vouchers
    Receipt = 3,      // Receipt vouchers
    Contra = 4,       // Bank-to-bank or cash-to-bank transfers
    Sales = 5,        // Sales-related entries
    Purchase = 6      // Purchase-related entries
}
```

---

## Account Types

```csharp
public enum AccountType
{
    Asset = 1,        // Assets (Cash, Bank, Inventory, etc.)
    Liability = 2,    // Liabilities (Creditors, Loans, etc.)
    Equity = 3,       // Equity (Capital, Reserves, etc.)
    Revenue = 4,      // Income/Revenue accounts
    Expense = 5       // Expense accounts
}
```

---

## Reports (No Models Required)

These reports are generated from existing data:

1. **Trial Balance** - Derived from Ledger entries
2. **Profit & Loss** - Derived from Revenue and Expense accounts in Ledger
3. **Balance Sheet** - Derived from Asset, Liability, and Equity accounts in Ledger

**Why No Models**: These are calculated reports, not stored data. Generated on-demand from Ledger and ChartOfAccount data.

---

## Key Design Principles

1. **Double-Entry Bookkeeping**: Every voucher must have balanced debits and credits
2. **Audit Trail**: Complete transaction history maintained in Ledger
3. **Performance Optimization**: Ledger stored separately for fast queries (can be derived)
4. **Data Integrity**: Balances calculated, not stored (prevents inconsistencies)
5. **Integration Ready**: Can link to Purchase, Sales, HR modules via ReferenceId
6. **Multi-Tenancy**: All models support company and period isolation

---

## Common Use Cases Supported

1. **Journal Entries**: Manual accounting entries
2. **Payment Vouchers**: Record payments to suppliers
3. **Receipt Vouchers**: Record receipts from customers
4. **Bank Reconciliation**: Track bank transactions
5. **Cash Management**: Track cash transactions
6. **Auto-Posting**: Automatic ledger creation from vouchers
7. **Integration**: Link to Purchase Orders, Sales Orders, Payroll

---

## Integration with Other Modules

### Purchase Module
- SupplierBill → Can create Payment Voucher
- PurchaseOrder → Can create Purchase Voucher

### Sales Module
- SalesOrder → Can create Sales Voucher
- PaymentCollection → Can create Receipt Voucher

### HR Module
- Payroll → Can create Payment Voucher

### Inventory Module
- StockAdjustment → Can create Journal Entry

---

## Files Reference

- `Models/Finance/ChartOfAccount.cs` - Chart of accounts master data
- `Models/Finance/VoucherEntry.cs` - Voucher entry with line items
- `Models/Finance/Ledger.cs` - Account ledger entries
- `Models/Finance/BankCashRegister.cs` - Bank and cash transactions
- `Models/Core/Enums.cs` - Contains `AccountType` and `VoucherType` enums

---

## Future Considerations

- Automatic voucher generation from Purchase/Sales transactions
- Bank statement import and reconciliation
- Multi-currency support
- Budget vs Actual reporting
- Financial year closing and opening balance transfer
- Integration with payment gateways for automatic bank register updates

---

*Last Updated: Optimized models by removing redundant calculated fields*

