using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.CRM;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("CRMActivity")]
    public class CRMActivityController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public CRMActivityController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<CRMActivity> GetAllActivities()
        {
            var activities = _db.CRMActivity.Find(x => x.isActive && !x.isDeleted).ToList();
            return activities;
        }

        [HttpGet("{id}")]
        public CRMActivity GetActivityById(string id)
        {
            var activity = _db.CRMActivity.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (activity == null)
                throw new KeyNotFoundException("Activity not found");

            return activity;
        }

        [HttpPost]
        public CRMActivity CreateActivity([FromBody] CRMActivity activity)
        {
            if (string.IsNullOrEmpty(activity.Subject))
                throw new BadHttpRequestException("Subject is required");

            // Always generate new Id, ignore any Id sent from client
            activity.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCreatedAuditFields(activity);

            // Set default ActivityDate if not provided
            if (activity.ActivityDate == default(DateTime))
                activity.ActivityDate = DateTime.Now;

            _db.CRMActivity.InsertOne(activity);

            return activity;
        }

        [HttpPut("{id}")]
        public CRMActivity UpdateActivity(string id, [FromBody] CRMActivity activity)
        {
            var existingActivity = _db.CRMActivity.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingActivity == null)
                throw new KeyNotFoundException("Activity not found");

            if (string.IsNullOrEmpty(activity.Subject))
                throw new BadHttpRequestException("Subject is required");

            activity.Id = id;
            activity.isActive = existingActivity.isActive;
            activity.isDeleted = existingActivity.isDeleted;
            activity.addedById = existingActivity.addedById;
            activity.addedOn = existingActivity.addedOn;
            SetModifiedAuditFields(activity);

            _db.CRMActivity.ReplaceOne(x => x.Id == id, activity);

            return activity;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteActivity(string id)
        {
            var activity = _db.CRMActivity.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (activity == null)
                throw new KeyNotFoundException("Activity not found");

            SetDeletedAuditFields(activity);

            _db.CRMActivity.ReplaceOne(x => x.Id == id, activity);

            return new MessageResponse { Message = "Activity deleted successfully" };
        }
    }
}

