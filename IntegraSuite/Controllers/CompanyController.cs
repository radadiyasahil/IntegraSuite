using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [ApiController]
    [Route("Company")]
    public class CompanyController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public CompanyController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Company> GetAllCompanies()
        {
            var companies = _db.Company.Find(x => x.isActive && !x.isDeleted).ToList();
            return companies;
        }

        [HttpGet("public/check-exists")]
        [AllowAnonymous]
        public CompanyExistsResponse CheckCompanyExists([FromQuery] string? companyName, [FromQuery] string? companyCode)
        {
            if (string.IsNullOrEmpty(companyName) && string.IsNullOrEmpty(companyCode))
                throw new BadHttpRequestException("CompanyName or CompanyCode is required");

            Company? company = null;
            if (!string.IsNullOrEmpty(companyName))
            {
                company = _db.Company.Find(c => c.CompanyName == companyName && c.isActive && !c.isDeleted).FirstOrDefault();
            }
            else if (!string.IsNullOrEmpty(companyCode))
            {
                company = _db.Company.Find(c => c.CompanyCode == companyCode && c.isActive && !c.isDeleted).FirstOrDefault();
            }

            return new CompanyExistsResponse
            {
                Exists = company != null,
                CompanyId = company?.Id,
                CompanyName = company?.CompanyName
            };
        }

        [HttpGet("public/by-name")]
        [AllowAnonymous]
        public CompanyInfoResponse GetCompanyByName([FromQuery] string companyName)
        {
            if (string.IsNullOrEmpty(companyName))
                throw new BadHttpRequestException("CompanyName is required");

            var company = _db.Company.Find(c => c.CompanyName == companyName && c.isActive && !c.isDeleted).FirstOrDefault();
            if (company == null)
                throw new KeyNotFoundException("Company not found");

            return new CompanyInfoResponse
            {
                Id = company.Id,
                CompanyName = company.CompanyName,
                CompanyCode = company.CompanyCode,
                Email = company.Email,
                PhoneNumber = company.PhoneNumber,
                City = company.City,
                State = company.State,
                Country = company.Country
            };
        }

        [HttpPost("public/create")]
        [AllowAnonymous]
        public CompanyCreateResponse CreateCompanyPublic([FromBody] CompanyRegistrationInfo companyInfo)
        {
            if (string.IsNullOrEmpty(companyInfo.CompanyName))
                throw new BadHttpRequestException("CompanyName is required");

            // Check if company name already exists
            var existingCompany = _db.Company.Find(c => c.CompanyName == companyInfo.CompanyName && c.isActive && !c.isDeleted).FirstOrDefault();
            if (existingCompany != null)
                throw new BadHttpRequestException("Company with this name already exists");

            // Create new company
            var company = new Company
            {
                Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
                CompanyName = companyInfo.CompanyName,
                CompanyCode = companyInfo.CompanyCode,
                Description = companyInfo.Description,
                Email = companyInfo.Email,
                PhoneNumber = companyInfo.PhoneNumber,
                Address = companyInfo.Address,
                City = companyInfo.City,
                State = companyInfo.State,
                Country = companyInfo.Country,
                PostalCode = companyInfo.PostalCode,
                GSTNumber = companyInfo.GSTNumber,
                PANNumber = companyInfo.PANNumber,
                RegistrationNumber = companyInfo.RegistrationNumber,
                isActive = true,
                isDeleted = false,
                addedOn = DateTime.Now
            };

            _db.Company.InsertOne(company);

            return new CompanyCreateResponse
            {
                Message = "Company created successfully",
                CompanyId = company.Id,
                CompanyName = company.CompanyName
            };
        }

        [HttpGet("{id}")]
        public Company GetCompanyById(string id)
        {
            var company = _db.Company.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (company == null)
                throw new KeyNotFoundException("Company not found");
            return company;
        }

        [HttpGet("my-company")]
        public Company GetMyCompany()
        {
            var userCompanyId = UserCompanyId;
            if (string.IsNullOrEmpty(userCompanyId))
            {
                // Try to get from database if not in token
                if (!string.IsNullOrEmpty(UserId))
                {
                    var user = _db.User.Find(u => u.Id == UserId && u.isActive && !u.isDeleted).FirstOrDefault();
                    userCompanyId = user?.CompanyId;
                }
            }

            if (string.IsNullOrEmpty(userCompanyId))
                throw new UnauthorizedAccessException("User CompanyId not found. Please ensure you are logged in and have a company assigned.");

            var company = _db.Company.Find(x => x.Id == userCompanyId && x.isActive && !x.isDeleted).FirstOrDefault();
            if (company == null)
                throw new KeyNotFoundException("Company not found");

            return company;
        }

        [HttpPost]
        public Company CreateCompany([FromBody] Company company)
        {
            if (string.IsNullOrEmpty(company.CompanyName))
                throw new BadHttpRequestException("CompanyName is required");

            // Check if company name already exists
            var existingCompany = _db.Company.Find(c => c.CompanyName == company.CompanyName && c.isActive && !c.isDeleted).FirstOrDefault();
            if (existingCompany != null)
                throw new BadHttpRequestException("Company with this name already exists");

            // Always generate new Id, ignore any Id sent from client
            company.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            
            // Set UserId to the logged-in user (company owner/creator)
            if (string.IsNullOrEmpty(company.UserId))
            {
                company.UserId = UserId;
            }

            SetCreatedAuditFields(company);

            _db.Company.InsertOne(company);

            // If user doesn't have CompanyId, assign this company to them
            if (!string.IsNullOrEmpty(UserId))
            {
                var user = _db.User.Find(u => u.Id == UserId && u.isActive && !u.isDeleted).FirstOrDefault();
                if (user != null && string.IsNullOrEmpty(user.CompanyId))
                {
                    user.CompanyId = company.Id;
                    _db.User.ReplaceOne(u => u.Id == UserId, user);
                }
            }

            return company;
        }

        [HttpPut("{id}")]
        public Company UpdateCompany(string id, [FromBody] Company company)
        {
            var existingCompany = _db.Company.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingCompany == null)
                throw new KeyNotFoundException("Company not found");

            if (string.IsNullOrEmpty(company.CompanyName))
                throw new BadHttpRequestException("CompanyName is required");

            // Check if company name already exists (excluding current company)
            var duplicateCompany = _db.Company.Find(c => c.CompanyName == company.CompanyName && c.Id != id && c.isActive && !c.isDeleted).FirstOrDefault();
            if (duplicateCompany != null)
                throw new BadHttpRequestException("Company with this name already exists");

            company.Id = id;
            company.isActive = existingCompany.isActive;
            company.isDeleted = existingCompany.isDeleted;
            company.addedById = existingCompany.addedById;
            company.addedOn = existingCompany.addedOn;
            company.UserId = existingCompany.UserId; // Preserve original owner
            SetModifiedAuditFields(company);

            _db.Company.ReplaceOne(x => x.Id == id, company);
            return company;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteCompany(string id)
        {
            var company = _db.Company.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (company == null)
                throw new KeyNotFoundException("Company not found");

            SetDeletedAuditFields(company);

            _db.Company.ReplaceOne(x => x.Id == id, company);
            return new MessageResponse { Message = "Company deleted successfully" };
        }

        [HttpPost("{companyId}/assign-user/{userId}")]
        public MessageResponse AssignUserToCompany(string companyId, string userId)
        {
            var company = _db.Company.Find(x => x.Id == companyId && x.isActive && !x.isDeleted).FirstOrDefault();
            if (company == null)
                throw new KeyNotFoundException("Company not found");

            var user = _db.User.Find(u => u.Id == userId && u.isActive && !u.isDeleted).FirstOrDefault();
            if (user == null)
                throw new KeyNotFoundException("User not found");

            user.CompanyId = companyId;
            user.modifiedById = UserId;
            user.modifiedOn = DateTime.Now;
            _db.User.ReplaceOne(u => u.Id == userId, user);

            return new MessageResponse { Message = "User assigned to company successfully" };
        }
    }
}

