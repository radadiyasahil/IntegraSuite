# Sales & Distribution Modules Design

## Overview

This document explains the design decisions for the Sales & Distribution modules, including the consolidation strategy to reduce data duplication.

---

## Design Decision: Document Consolidation

### Problem
Separate collections for `SalesInvoice` and `DeliveryChallan` created data duplication since invoice and delivery data could be derived from `SalesOrder`.

### Solution
Consolidate invoice and delivery information directly into `SalesOrder` collection, eliminating the need for separate collections while maintaining all necessary business data.

---

## Collections Removed

### ❌ SalesInvoice (Removed)
**Reason**: Invoice data (number, date, amount, tax) is now stored directly in `SalesOrder` collection. PDF invoices are generated on-demand and stored in `DocumentStorage`.

**Data Migration**:
- Invoice fields → Added to `SalesOrder`: `InvoiceNumber`, `InvoiceDate`, `InvoiceDueDate`, `InvoiceAmount`, `InvoiceTaxAmount`

### ❌ DeliveryChallan (Removed)
**Reason**: Delivery details (challan number, delivery date) are now stored directly in `SalesOrder` collection. PDF challans are generated on-demand and stored in `DocumentStorage`.

**Data Migration**:
- Delivery fields → Added to `SalesOrder`: `ChallanNumber`, `DeliveryDate`, `DeliveryReferenceNumber`, `DeliveryDivisionId`

---

## Collections Kept

### ✅ GoodsReceiptNote (GRN) - **MUST KEEP**
**Why**: This is **critical transactional data**, not just a document.
- Tracks **actual quantities received** (may differ from PurchaseOrder)
- Triggers **stock updates** in inventory system
- Required for quality checks, disputes, and inventory management
- Contains business logic data, not just PDF generation data

**Business Flow**:
```
PurchaseOrder (Ordered: 100 units)
    ↓
GRN Created (Received: 95 units) ← Critical data stored here
    ↓
Stock Updated (95 units added to inventory)
```

### ✅ SupplierBill - **MUST KEEP**
**Why**: This is **external data** you receive from suppliers, not data you generate.
- Bill is **received from supplier** (you don't create it)
- Supplier's bill number, date, amounts are external data
- Required for accounts payable and payment tracking
- You **enter** this data, not generate it

**Business Flow**:
```
Supplier sends bill → You enter it in SupplierBill collection → Track payment
```

---

## Updated SalesOrder Model

The `SalesOrder` now includes invoice and delivery information:

### Invoice Fields (in SalesOrder):
- `InvoiceNumber` - Generated when invoice is created (INV-2024-001)
- `InvoiceDate` - Date when invoice was generated
- `InvoiceDueDate` - Due date for payment
- `InvoiceAmount` - Final invoice amount (may differ from TotalAmount after discounts/taxes)
- `InvoiceTaxAmount` - Tax amount on invoice
- `InvoicePdfPath` - Path/URL to generated invoice PDF

### Delivery Fields (in SalesOrder):
- `ChallanNumber` - Generated when goods are dispatched (DC-2024-001)
- `DeliveryDate` - Actual delivery date
- `DeliveryReferenceNumber` - Customer PO/Reference number
- `DeliveryDivisionId` - Warehouse/branch from where goods dispatched
- `ChallanPdfPath` - Path/URL to generated delivery challan PDF

---

## PDF Storage in Source Collections

PDF paths are stored directly in the source collections, not in a separate collection.

### Fields Added:
- **SalesOrder**: `InvoicePdfPath`, `ChallanPdfPath`
- **PurchaseOrder**: `OrderPdfPath`
- **GoodsReceiptNote**: `GrnPdfPath`
- **SupplierBill**: `BillPdfPath`

### Workflow:
```
1. User creates SalesOrder
2. User generates Invoice PDF → Invoice data saved in SalesOrder fields
3. PDF generated and saved to file system/cloud storage
4. PDF path stored in SalesOrder.InvoicePdfPath
5. User can download PDF using the stored path
```

---

## Updated References

### PaymentCollection
- Changed: `SalesInvoiceId` → `SalesOrderId`
- Now references SalesOrder directly

### CustomerReturn
- Changed: `SalesInvoiceId`, `DeliveryChallanId` → `SalesOrderId`
- Now references SalesOrder directly

---

## Business Flow Examples

### Sales Flow (After Consolidation):
```
1. SalesOrder Created
   - OrderNumber: SO-2024-001
   - TotalAmount: 10,000
   
2. Invoice Generated (when ready to bill)
   - InvoiceNumber: INV-2024-001 (added to SalesOrder)
   - InvoiceDate: 2024-01-15 (added to SalesOrder)
   - InvoiceAmount: 10,000 + Tax (added to SalesOrder)
   - PDF generated → Path stored in SalesOrder.InvoicePdfPath
   
3. Goods Delivered (when dispatched)
   - ChallanNumber: DC-2024-001 (added to SalesOrder)
   - DeliveryDate: 2024-01-20 (added to SalesOrder)
   - PDF generated → Path stored in SalesOrder.ChallanPdfPath
   
4. Payment Received
   - PaymentCollection references SalesOrderId
   - Links payment to the order/invoice
```

---

## PDF Storage in Source Collections

PDF paths are stored directly in source collections:

- **SalesOrder**: `InvoicePdfPath`, `ChallanPdfPath`
- **PurchaseOrder**: `OrderPdfPath`
- **GoodsReceiptNote**: `GrnPdfPath`
- **SupplierBill**: `BillPdfPath`

## Benefits of This Approach

1. ✅ **Reduced Duplication** - Invoice and delivery data stored once in SalesOrder
2. ✅ **Simplified Queries** - All sales data in one place
3. ✅ **No Separate Collection** - PDF paths stored directly in source documents
4. ✅ **Maintained Business Logic** - Critical data (GRN, SupplierBill) still separate
5. ✅ **Easy Downloads** - PDF paths stored with related data

---

## Files Reference

- `Models/Sales/SalesOrder.cs` - Main sales order model (includes invoice & delivery data)
- `Models/Sales/PaymentCollection.cs` - Payment tracking
- `Models/Sales/CustomerReturn.cs` - Customer returns
- `Models/Procurement/GoodsReceiptNote.cs` - **Kept** (critical inventory data, includes `GrnPdfPath`)
- `Models/Procurement/SupplierBill.cs` - **Kept** (external supplier data, includes `BillPdfPath`)
- `Models/Procurement/PurchaseOrder.cs` - Includes `OrderPdfPath`

---

*Last Updated: Consolidated SalesInvoice and DeliveryChallan into SalesOrder, added DocumentStorage for PDF management*

