# Procurement & Inventory Modules Design

## Overview

This document explains the design decisions and business flow for the Procurement & Inventory modules in IntegraSuite. These modules handle the complete purchase-to-payment lifecycle for enterprise-level businesses including production companies, wholesalers, shopkeepers, dealers, and distributors.

---

## Modules Included

1. **Purchase Order** - Order placed with supplier (includes request workflow)
2. **Goods Receipt Note (GRN)** - Receipt of goods from supplier
3. **Supplier Bill Entry** - Bill/invoice received from supplier
4. **Stock Ledger** - Complete stock transaction history
5. **Stock Transfer** - Transfer of stock between divisions/branches
6. **Stock Adjustment** - Stock adjustments (damage, expiry, etc.)

---

## Business Flow Explanation

### Scenario 1: You are a Buyer (Your Company uses IntegraSuite)

This is the **most common scenario**. Your company (using IntegraSuite) purchases from suppliers:

#### Flow:
```
1. Purchase Order (Internal Document)
   ↓
2. Goods Receipt Note (GRN) - Created when goods arrive
   ↓
3. Supplier Bill Entry - Entered when bill received
   ↓
4. Stock Ledger - Auto-updated on GRN
```

#### Detailed Explanation:

**1. Purchase Order**
- **Who Creates**: YOU (your company using IntegraSuite)
- **When**: When you need to order materials/goods
- **Action**: You create PO in the system, then send it to supplier (email/print)
- **Supplier Action**: Receives PO (paper/email - doesn't need software)
- **Status Workflow**: 
  - `Draft` = Creating the request
  - `Pending` = Submitted for approval
  - `Approved` = Approved, ready to send to supplier
  - `Sent` = Sent to supplier
  - `PartiallyReceived` = Goods partially received
  - `Completed` = Order fulfilled
  - `Cancelled` = Rejected or cancelled

**2. Goods Receipt Note (GRN)**
- **Who Creates**: YOU (when goods arrive at your warehouse)
- **When**: Goods physically arrive at your location
- **Action**: You verify goods and create GRN in the system
- **Result**: Updates stock in your system automatically
- **Supplier Action**: None (just delivers goods)
- **Note**: `PurchaseOrderId` is optional - goods may come without PO (direct purchases)

**3. Supplier Bill Entry**
- **Who Creates**: YOU (manual entry into your system)
- **When**: When you receive bill/invoice from supplier
- **Input**: Supplier sends bill (paper/PDF/email)
- **Action**: You enter the bill details in your system
- **Supplier Action**: None (just sends bill)
- **Link**: Can be linked to GRN via `GRNId` (optional)

**4. Stock Ledger**
- **Who Creates**: System (auto-generated)
- **When**: On every stock transaction (GRN, Transfer, Adjustment, Sales, etc.)
- **Purpose**: Complete audit trail of all stock movements

### Key Point: **Supplier Doesn't Need Software!**

All documents (PurchaseOrder, GRN, SupplierBill) are **YOUR internal documents**. The supplier:
- ✅ Receives PO via email/print
- ✅ Delivers goods physically
- ✅ Sends bill via email/post
- ❌ Does NOT need to use IntegraSuite
- ❌ Does NOT need any software

---

### Scenario 2: You are a Supplier (To Other Companies)

When YOUR company acts as a supplier to others, you need **Sales Modules** (separate from Purchase modules):

- **Sales Order** - Create and send to your customer
- **Delivery Challan** - Create when dispatching goods
- **Sales Invoice** - Create and send to customer

These are handled in the **Sales Modules**, not Purchase modules.

---

## Design Decision: PurchaseRequest Removal

### Original Design (With PurchaseRequest)
```
PurchaseRequest (Draft/Pending/Approved)
  ↓ (when approved)
PurchaseOrder (created from request)
  → Duplicate data stored
```

**Problem**: Data duplication - once request is approved, all data is already in PurchaseOrder.

### Final Design (Without PurchaseRequest)
```
PurchaseOrder with Status:
  Draft → Pending → Approved → Sent → PartiallyReceived/Completed
  Cancelled (for rejected/cancelled)
```

**Solution**: Single collection handles complete lifecycle from request to completion.

### Benefits of Removing PurchaseRequest:

1. ✅ **No Data Duplication** - All data stays in one place
2. ✅ **Simpler Model Structure** - One collection instead of two
3. ✅ **Complete Lifecycle** - Request → Approval → Order → Completion in one model
4. ✅ **Status-Driven Workflow** - Handles entire process with status enum
5. ✅ **Rejected Requests** - Tracked with `Cancelled` status

### PurchaseOrderStatus Enum:

```csharp
public enum PurchaseOrderStatus
{
    Draft = 1,              // Creating request
    Pending = 2,            // Submitted for approval
    Approved = 3,           // Approved, ready to send
    Sent = 4,               // Sent to supplier
    PartiallyReceived = 5,  // Goods partially received
    Completed = 6,          // Order fulfilled
    Cancelled = 7           // Rejected or cancelled
}
```

---

## Model Relationships

### Purchase Order
- **SupplierId** → References `Supplier` collection
- **RequestedByUserId** → References `User` collection (who created the request/order)
- **CompanyId** → References `Company` collection
- **PeriodId** → References `Period` collection

### Goods Receipt Note (GRN)
- **PurchaseOrderId** → References `PurchaseOrder` (optional - goods may come without PO)
- **SupplierId** → References `Supplier` collection
- **DivisionId** → References `Division` collection (warehouse/branch where goods received)
- **CompanyId** → References `Company` collection
- **PeriodId** → References `Period` collection

### Supplier Bill
- **SupplierId** → References `Supplier` collection
- **GRNId** → References `GoodsReceiptNote` collection (optional - bill may not be linked to GRN)
- **CompanyId** → References `Company` collection
- **PeriodId** → References `Period` collection

---

## Key Design Principles

1. **Internal Documents Only**: All purchase documents are created by YOUR company, not suppliers
2. **No External Dependency**: Suppliers don't need to use any software
3. **Flexible Workflow**: GRN can be created with or without Purchase Order
4. **Complete Audit Trail**: Stock Ledger tracks all movements automatically
5. **Multi-Tenancy**: All models include `CompanyId` and `PeriodId` for data isolation
6. **Status-Driven**: Workflow managed through status enums, not separate collections

---

## Common Use Cases Supported

1. **Standard Purchase Flow**: PO → GRN → Supplier Bill
2. **Direct Purchase**: GRN without PO (for immediate purchases)
3. **Partial Receipts**: Multiple GRNs for one PO
4. **Stock Transfers**: Move stock between branches/divisions
5. **Stock Adjustments**: Handle damage, expiry, discrepancies
6. **Multi-Branch**: Support multiple warehouses/branches per company

---

## Future Considerations

- Sales modules will handle when your company acts as a supplier
- Integration with accounting modules for automatic ledger entries
- Barcode/QR code support for GRN creation
- Email notifications for PO status changes
- Supplier portal (optional - if suppliers want to track their orders)

---

## Files Reference

- `Models/PurchaseOrder.cs` - Purchase order model (includes request workflow)
- `Models/GoodsReceiptNote.cs` - GRN model
- `Models/SupplierBill.cs` - Supplier bill entry model
- `Models/StockLedger.cs` - Stock transaction ledger
- `Models/StockTransfer.cs` - Inter-division stock transfers
- `Models/StockAdjustment.cs` - Stock adjustments
- `Models/Enums.cs` - Contains `PurchaseOrderStatus` enum

---

*Last Updated: Design consolidated to remove PurchaseRequest and use PurchaseOrder for complete lifecycle*

