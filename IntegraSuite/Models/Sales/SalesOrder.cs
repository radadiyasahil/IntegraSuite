using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Sales
{
    /// <summary>
    /// Sales Order - Order received from customer
    /// </summary>
    public class SalesOrder : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string OrderNumber { get; set; } // SO-2024-001
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public decimal TotalAmount { get; set; }
        public SalesOrderStatus Status { get; set; } = SalesOrderStatus.Draft;

        // ========== Invoice Information (stored here instead of separate SalesInvoice) ==========
        public InvoiceInformation? InvoiceInfo { get; set; } // Invoice details

        // ========== Delivery Information (stored here instead of separate DeliveryChallan) ==========
        public DeliveryInformation? DeliveryInfo { get; set; } // Delivery challan details

        [BsonRepresentation(BsonType.ObjectId)]
        public string CustomerId { get; set; } // Reference to Customer collection (CompanyId and PeriodId can be derived from Customer)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CreatedByUserId { get; set; } // Reference to User collection (who created the order)
    }

    public class InvoiceInformation
    {
        public string? InvoiceNumber { get; set; } // Generated when invoice is created (INV-2024-001)
        public DateTime? InvoiceDate { get; set; } // Date when invoice was generated
        public DateTime? InvoiceDueDate { get; set; } // Due date for payment
        public decimal? InvoiceAmount { get; set; } // Final invoice amount (may differ from TotalAmount after discounts/taxes)
        public decimal? InvoiceTaxAmount { get; set; } // Tax amount on invoice
        public string? InvoicePdfPath { get; set; } // Path/URL to generated invoice PDF
    }

    public class DeliveryInformation
    {
        public string? ChallanNumber { get; set; } // Generated when goods are dispatched (DC-2024-001)
        public DateTime? DeliveryDate { get; set; } // Actual delivery date
        public string? DeliveryReferenceNumber { get; set; } // Customer PO/Reference number
        public string? ChallanPdfPath { get; set; } // Path/URL to generated delivery challan PDF

        [BsonRepresentation(BsonType.ObjectId)]
        public string? DeliveryDivisionId { get; set; } // Reference to Division collection (warehouse/branch from where goods dispatched)
    }
}

