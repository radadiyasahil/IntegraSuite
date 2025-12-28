using IntegraSuite.Models;
using IntegraSuite.Models.Subscription;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    public class SubscriptionController : Controller
    {
        public IntegraSuiteDbContext db { get; set; }

        [HttpGet]
        public List<Subscription> Get()
        {
            return db.Subscription.AsQueryable().ToList();
        }
    }
}
