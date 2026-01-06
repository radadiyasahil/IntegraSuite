using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Tax")]
    public class TaxController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public TaxController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Tax> GetAllTaxes()
        {
            var taxes = _db.Tax.Find(x => x.isActive && !x.isDeleted).ToList();
            return taxes;
        }

        [HttpGet("{id}")]
        public Tax GetTaxById(string id)
        {
            var tax = _db.Tax.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (tax == null)
                throw new KeyNotFoundException("Tax not found");
            return tax;
        }

        [HttpPost]
        public Tax CreateTax([FromBody] Tax tax)
        {
            if (string.IsNullOrEmpty(tax.TaxName))
                throw new BadHttpRequestException("TaxName is required");

            // Always generate new Id, ignore any Id sent from client
            tax.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCompanyIdIfNotSet(tax, _db);
            SetCreatedAuditFields(tax);

            _db.Tax.InsertOne(tax);
            return tax;
        }

        [HttpPut("{id}")]
        public Tax UpdateTax(string id, [FromBody] Tax tax)
        {
            var existingTax = _db.Tax.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingTax == null)
                throw new KeyNotFoundException("Tax not found");

            if (string.IsNullOrEmpty(tax.TaxName))
                throw new BadHttpRequestException("TaxName is required");

            tax.Id = id;
            tax.isActive = existingTax.isActive;
            tax.isDeleted = existingTax.isDeleted;
            tax.addedById = existingTax.addedById;
            tax.addedOn = existingTax.addedOn;
            SetModifiedAuditFields(tax);

            _db.Tax.ReplaceOne(x => x.Id == id, tax);
            return tax;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteTax(string id)
        {
            var tax = _db.Tax.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (tax == null)
                throw new KeyNotFoundException("Tax not found");

            SetDeletedAuditFields(tax);

            _db.Tax.ReplaceOne(x => x.Id == id, tax);
            return new MessageResponse { Message = "Tax deleted successfully" };
        }
    }
}

