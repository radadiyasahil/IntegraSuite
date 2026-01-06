using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Customer")]
    public class CustomerController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public CustomerController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Customer> GetAllCustomers()
        {
            var customers = _db.Customer.Find(x => x.isActive && !x.isDeleted).ToList();
            return customers;
        }

        [HttpGet("{id}")]
        public Customer GetCustomerById(string id)
        {
            var customer = _db.Customer.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (customer == null)
                throw new KeyNotFoundException("Customer not found");
            return customer;
        }

        [HttpPost]
        public Customer CreateCustomer([FromBody] Customer customer)
        {
            if (string.IsNullOrEmpty(customer.CustomerName))
                throw new BadHttpRequestException("CustomerName is required");

            customer.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCompanyIdIfNotSet(customer, _db);
            SetCreatedAuditFields(customer);

            _db.Customer.InsertOne(customer);
            return customer;
        }

        [HttpPut("{id}")]
        public Customer UpdateCustomer(string id, [FromBody] Customer customer)
        {
            var existingCustomer = _db.Customer.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingCustomer == null)
                throw new KeyNotFoundException("Customer not found");

            if (string.IsNullOrEmpty(customer.CustomerName))
                throw new BadHttpRequestException("CustomerName is required");

            customer.Id = id;
            customer.isActive = existingCustomer.isActive;
            customer.isDeleted = existingCustomer.isDeleted;
            customer.addedById = existingCustomer.addedById;
            customer.addedOn = existingCustomer.addedOn;
            SetModifiedAuditFields(customer);

            _db.Customer.ReplaceOne(x => x.Id == id, customer);
            return customer;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteCustomer(string id)
        {
            var customer = _db.Customer.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (customer == null)
                throw new KeyNotFoundException("Customer not found");

            SetDeletedAuditFields(customer);

            _db.Customer.ReplaceOne(x => x.Id == id, customer);
            return new MessageResponse { Message = "Customer deleted successfully" };
        }
    }
}

