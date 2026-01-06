using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Category")]
    public class CategoryController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public CategoryController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Category> GetAllCategories()
        {
            // Get user's CompanyId
            var userCompanyId = UserCompanyId;
            if (string.IsNullOrEmpty(userCompanyId) && !string.IsNullOrEmpty(UserId))
            {
                var user = _db.User.Find(u => u.Id == UserId && u.isActive && !u.isDeleted).FirstOrDefault();
                userCompanyId = user?.CompanyId;
            }

            if (string.IsNullOrEmpty(userCompanyId))
                throw new UnauthorizedAccessException("User CompanyId not found. Please ensure you are logged in and have a CompanyId assigned.");

            // Only return categories from user's company
            var categories = _db.Category.Find(x => x.CompanyId == userCompanyId && x.isActive && !x.isDeleted).ToList();
            return categories;
        }

        [HttpGet("{id}")]
        public Category GetCategoryById(string id)
        {
            var category = _db.Category.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (category == null)
                throw new KeyNotFoundException("Category not found");
            
            // Validate company access
            ValidateCompanyAccess(category.CompanyId, _db);
            
            return category;
        }

        [HttpPost]
        public Category CreateCategory([FromBody] Category category)
        {
            if (string.IsNullOrEmpty(category.CategoryName))
                throw new BadHttpRequestException("CategoryName is required");

            // Always generate new Id, ignore any Id sent from client
            category.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            
            // Set CompanyId from logged-in user if not provided
            SetCompanyIdIfNotSet(category, _db);
            
            SetCreatedAuditFields(category);

            _db.Category.InsertOne(category);
            return category;
        }

        [HttpPut("{id}")]
        public Category UpdateCategory(string id, [FromBody] Category category)
        {
            var existingCategory = _db.Category.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingCategory == null)
                throw new KeyNotFoundException("Category not found");

            // Validate company access
            ValidateCompanyAccess(existingCategory.CompanyId, _db);

            if (string.IsNullOrEmpty(category.CategoryName))
                throw new BadHttpRequestException("CategoryName is required");

            category.Id = id;
            category.CompanyId = existingCategory.CompanyId; // Preserve CompanyId - cannot be changed
            category.isActive = existingCategory.isActive;
            category.isDeleted = existingCategory.isDeleted;
            category.addedById = existingCategory.addedById;
            category.addedOn = existingCategory.addedOn;
            SetModifiedAuditFields(category);

            _db.Category.ReplaceOne(x => x.Id == id, category);
            return category;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteCategory(string id)
        {
            var category = _db.Category.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (category == null)
                throw new KeyNotFoundException("Category not found");

            // Validate company access
            ValidateCompanyAccess(category.CompanyId, _db);

            SetDeletedAuditFields(category);

            _db.Category.ReplaceOne(x => x.Id == id, category);
            return new MessageResponse { Message = "Category deleted successfully" };
        }
    }
}

