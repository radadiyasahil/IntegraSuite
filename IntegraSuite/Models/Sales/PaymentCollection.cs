using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Sales
{
    /// <summary>
    /// Payment Collection - Payment received from customer
    /// </summary>
    public class PaymentCollection : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string PaymentNumber { get; set; } // PAY-2024-001
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? ReferenceNumber { get; set; } // Cheque number, Transaction ID, UPI reference, etc.
        public string? Remarks { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string CustomerId { get; set; } // Reference to Customer collection (CompanyId and PeriodId can be derived from Customer)

        [BsonRepresentation(BsonType.ObjectId)]
        public string? SalesOrderId { get; set; } // Reference to SalesOrder collection (optional - payment may not be against specific order/invoice)
    }
}

