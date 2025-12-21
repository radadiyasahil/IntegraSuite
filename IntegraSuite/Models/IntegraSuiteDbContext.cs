using MongoDB.Driver;

namespace IntegraSuite.Models
{
    public class IntegraSuiteDbContext
    {
        public IntegraSuiteDbContext()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var db = client.GetDatabase("IntegraSuite");

            Subscription = db.GetCollection<Subscription>("Subscription");
            Module = db.GetCollection<Module>("Module");
            SubscriptionPlanConfiguration = db.GetCollection<SubscriptionPlanConfiguration>("SubscriptionPlanConfiguration");
        }
        public readonly IMongoCollection<Subscription> Subscription;
        public readonly IMongoCollection<Module> Module;
        public readonly IMongoCollection<SubscriptionPlanConfiguration> SubscriptionPlanConfiguration;
    }
}
