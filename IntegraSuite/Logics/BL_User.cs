using IntegraSuite.Models;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Logics
{
    public class BL_User
    {
        public IntegraSuiteDbContext db { get; set; }
        public List<User> GetAll()
        {
            return db.User.AsQueryable().Where(x => x.isActive).ToList();
        }

        public User GetById(string id)
        {
            return db.User.Find(x => x.Id == id && x.isActive).FirstOrDefault();
        }

        public void Insert(User user)
        {
            user.isDeleted = false;
            user.isActive = true;
            user.addedById = user.Id;
            user.addedOn = DateTime.Now;
            db.User.InsertOne(user);
        }
    }
}
