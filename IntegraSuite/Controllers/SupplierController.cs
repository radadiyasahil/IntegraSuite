using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Supplier")]
    public class SupplierController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public SupplierController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Supplier> GetAllSuppliers()
        {
            var suppliers = _db.Supplier.Find(x => x.isActive && !x.isDeleted).ToList();
            return suppliers;
        }

        [HttpGet("{id}")]
        public Supplier GetSupplierById(string id)
        {
            var supplier = _db.Supplier.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (supplier == null)
                throw new KeyNotFoundException("Supplier not found");
            return supplier;
        }

        [HttpPost]
        public Supplier CreateSupplier([FromBody] Supplier supplier)
        {
            if (string.IsNullOrEmpty(supplier.SupplierName))
                throw new BadHttpRequestException("SupplierName is required");

            supplier.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCompanyIdIfNotSet(supplier, _db);
            SetCreatedAuditFields(supplier);

            _db.Supplier.InsertOne(supplier);
            return supplier;
        }

        [HttpPut("{id}")]
        public Supplier UpdateSupplier(string id, [FromBody] Supplier supplier)
        {
            var existingSupplier = _db.Supplier.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingSupplier == null)
                throw new KeyNotFoundException("Supplier not found");

            if (string.IsNullOrEmpty(supplier.SupplierName))
                throw new BadHttpRequestException("SupplierName is required");

            supplier.Id = id;
            supplier.isActive = existingSupplier.isActive;
            supplier.isDeleted = existingSupplier.isDeleted;
            supplier.addedById = existingSupplier.addedById;
            supplier.addedOn = existingSupplier.addedOn;
            SetModifiedAuditFields(supplier);

            _db.Supplier.ReplaceOne(x => x.Id == id, supplier);
            return supplier;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteSupplier(string id)
        {
            var supplier = _db.Supplier.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (supplier == null)
                throw new KeyNotFoundException("Supplier not found");

            SetDeletedAuditFields(supplier);

            _db.Supplier.ReplaceOne(x => x.Id == id, supplier);
            return new MessageResponse { Message = "Supplier deleted successfully" };
        }
    }
}

