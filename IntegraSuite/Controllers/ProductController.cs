using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Product")]
    public class ProductController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public ProductController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Product> GetAllProducts()
        {
            var products = _db.Product.Find(x => x.isActive && !x.isDeleted).ToList();
            return products;
        }

        [HttpGet("{id}")]
        public Product GetProductById(string id)
        {
            var product = _db.Product.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (product == null)
                throw new KeyNotFoundException("Product not found");
            return product;
        }

        [HttpPost]
        public Product CreateProduct([FromBody] Product product)
        {
            if (string.IsNullOrEmpty(product.ProductName))
                throw new BadHttpRequestException("ProductName is required");

            product.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCompanyIdIfNotSet(product, _db);
            SetCreatedAuditFields(product);

            _db.Product.InsertOne(product);
            return product;
        }

        [HttpPut("{id}")]
        public Product UpdateProduct(string id, [FromBody] Product product)
        {
            var existingProduct = _db.Product.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingProduct == null)
                throw new KeyNotFoundException("Product not found");

            if (string.IsNullOrEmpty(product.ProductName))
                throw new BadHttpRequestException("ProductName is required");

            product.Id = id;
            product.isActive = existingProduct.isActive;
            product.isDeleted = existingProduct.isDeleted;
            product.addedById = existingProduct.addedById;
            product.addedOn = existingProduct.addedOn;
            SetModifiedAuditFields(product);

            _db.Product.ReplaceOne(x => x.Id == id, product);
            return product;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteProduct(string id)
        {
            var product = _db.Product.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (product == null)
                throw new KeyNotFoundException("Product not found");

            SetDeletedAuditFields(product);

            _db.Product.ReplaceOne(x => x.Id == id, product);
            return new MessageResponse { Message = "Product deleted successfully" };
        }
    }
}

