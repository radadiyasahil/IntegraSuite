using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.CRM;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Lead")]
    public class LeadController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public LeadController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Lead> GetAllLeads()
        {
            var leads = _db.Lead.Find(x => x.isActive && !x.isDeleted).ToList();
            return leads;
        }

        [HttpGet("{id}")]
        public Lead GetLeadById(string id)
        {
            var lead = _db.Lead.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (lead == null)
                throw new KeyNotFoundException("Lead not found");

            return lead;
        }

        [HttpPost]
        public Lead CreateLead([FromBody] Lead lead)
        {
            if (string.IsNullOrEmpty(lead.LeadName))
                throw new BadHttpRequestException("LeadName is required");

            // Generate new Id for new record (ignore any Id sent from client)
            lead.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCreatedAuditFields(lead);

            _db.Lead.InsertOne(lead);

            return lead;
        }

        [HttpPut("{id}")]
        public Lead UpdateLead(string id, [FromBody] Lead lead)
        {
            var existingLead = _db.Lead.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingLead == null)
                throw new KeyNotFoundException("Lead not found");

            if (string.IsNullOrEmpty(lead.LeadName))
                throw new BadHttpRequestException("LeadName is required");

            lead.Id = id;
            lead.isActive = existingLead.isActive;
            lead.isDeleted = existingLead.isDeleted;
            lead.addedById = existingLead.addedById;
            lead.addedOn = existingLead.addedOn;
            SetModifiedAuditFields(lead);

            _db.Lead.ReplaceOne(x => x.Id == id, lead);

            return lead;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteLead(string id)
        {
            var lead = _db.Lead.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (lead == null)
                throw new KeyNotFoundException("Lead not found");

            SetDeletedAuditFields(lead);

            _db.Lead.ReplaceOne(x => x.Id == id, lead);

            return new MessageResponse { Message = "Lead deleted successfully" };
        }
    }
}

