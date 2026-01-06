using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using IntegraSuite.Models;
using IntegraSuite.Models.Subscription;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SubscriptionController : ControllerBase
    {
        private readonly IntegraSuiteDbContext _db;

        public SubscriptionController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<SubscriptionListResponse> GetAllSubscriptions()
        {
            var subscriptions = _db.Subscription.AsQueryable()
                .Where(x => x.isActive && !x.isDeleted)
                .ToList();

            return subscriptions.Select(s => SubscriptionMapper.ToListView(s)).ToList();
        }

        [HttpGet("{id}")]
        public SubscriptionResponse GetSubscriptionById(string id)
        {
            var subscription = _db.Subscription.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (subscription == null)
                throw new KeyNotFoundException("Subscription not found");

            return SubscriptionMapper.ToView(subscription);
        }

        [HttpPost]
        public SubscriptionResponse CreateSubscription([FromBody] SubscriptionRequest request)
        {
            if (string.IsNullOrEmpty(request.CompanyId) || string.IsNullOrEmpty(request.UserId) || 
                !request.PlanType.HasValue || string.IsNullOrEmpty(request.PlanName) ||
                !request.StartDate.HasValue || !request.EndDate.HasValue)
                throw new BadHttpRequestException("CompanyId, UserId, PlanType, PlanName, StartDate, and EndDate are required");

            var subscription = SubscriptionMapper.ToModel(request);
            subscription.addedById = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _db.Subscription.InsertOne(subscription);

            return SubscriptionMapper.ToView(subscription);
        }

        [HttpPut("{id}")]
        public SubscriptionResponse UpdateSubscription(string id, [FromBody] SubscriptionRequest request)
        {
            var subscription = _db.Subscription.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (subscription == null)
                throw new KeyNotFoundException("Subscription not found");

            subscription = SubscriptionMapper.ToModel(request, subscription);
            subscription.modifiedById = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _db.Subscription.ReplaceOne(x => x.Id == id, subscription);

            return SubscriptionMapper.ToView(subscription);
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteSubscription(string id)
        {
            var subscription = _db.Subscription.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (subscription == null)
                throw new KeyNotFoundException("Subscription not found");

            subscription.isDeleted = true;
            subscription.isActive = false;
            subscription.deletedById = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            subscription.deletedOn = DateTime.Now;
            subscription.Status = SubscriptionStatus.Cancelled;
            subscription.CancellationDate = DateTime.Now;

            _db.Subscription.ReplaceOne(x => x.Id == id, subscription);
            return new MessageResponse { Message = "Subscription deleted successfully" };
        }
    }
}
