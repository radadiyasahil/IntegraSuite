using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using IntegraSuite.Models;
using IntegraSuite.Models.Core;
using IntegraSuite.Logics;
using IntegraSuite.Services;
using IntegraSuite.Utils;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [ApiController]
    [Route("User")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IntegraSuiteDbContext _db;
        private readonly JwtService _jwtService;
        private readonly BL_User _blUser;

        public UserController(IntegraSuiteDbContext db, JwtService jwtService)
        {
            _db = db;
            _jwtService = jwtService;
            _blUser = new BL_User { db = db };
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public RegisterResponse Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                throw new BadHttpRequestException("Email and password are required");

            var existingUser = _db.User.Find(u => u.Email == request.Email).FirstOrDefault();
            if (existingUser != null)
                throw new BadHttpRequestException("Email already exists");

            string? companyId = null;
            bool isCompanyOwner = false;

            // Option 1: Join existing company by CompanyId
            if (!string.IsNullOrEmpty(request.CompanyId))
            {
                var existingCompany = _db.Company.Find(c => c.Id == request.CompanyId && c.isActive && !c.isDeleted).FirstOrDefault();
                if (existingCompany == null)
                    throw new BadHttpRequestException("Company not found or is not active");
                companyId = request.CompanyId;
                isCompanyOwner = false; // Joining existing company
            }
            // Option 2: Join existing company by CompanyName or CompanyCode
            else if (!string.IsNullOrEmpty(request.CompanyName) || !string.IsNullOrEmpty(request.CompanyCode))
            {
                Company? existingCompany = null;
                
                if (!string.IsNullOrEmpty(request.CompanyName))
                {
                    existingCompany = _db.Company.Find(c => c.CompanyName == request.CompanyName && c.isActive && !c.isDeleted).FirstOrDefault();
                }
                else if (!string.IsNullOrEmpty(request.CompanyCode))
                {
                    existingCompany = _db.Company.Find(c => c.CompanyCode == request.CompanyCode && c.isActive && !c.isDeleted).FirstOrDefault();
                }

                if (existingCompany != null)
                {
                    // Company exists - join it
                    companyId = existingCompany.Id;
                    isCompanyOwner = false;
                }
                else
                {
                    // Company doesn't exist - create new one (first user)
                    if (string.IsNullOrEmpty(request.CompanyName))
                        throw new BadHttpRequestException("Company name is required to create a new company");

                    var newCompany = new Company
                    {
                        Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
                        CompanyName = request.CompanyName,
                        CompanyCode = request.CompanyCode,
                        Description = request.CompanyDescription,
                        Email = request.CompanyEmail,
                        PhoneNumber = request.CompanyPhoneNumber,
                        Address = request.CompanyAddress,
                        City = request.CompanyCity,
                        State = request.CompanyState,
                        Country = request.CompanyCountry,
                        PostalCode = request.CompanyPostalCode,
                        GSTNumber = request.CompanyGSTNumber,
                        PANNumber = request.CompanyPANNumber,
                        RegistrationNumber = request.CompanyRegistrationNumber,
                        isActive = true,
                        isDeleted = false,
                        addedOn = DateTime.Now
                    };

                    _db.Company.InsertOne(newCompany);
                    companyId = newCompany.Id;
                    isCompanyOwner = true; // First user is the owner
                }
            }
            // Option 3: Create new company with full company info
            else if (request.Company != null && !string.IsNullOrEmpty(request.Company.CompanyName))
            {
                // Check if company name already exists
                var existingCompany = _db.Company.Find(c => c.CompanyName == request.Company.CompanyName && c.isActive && !c.isDeleted).FirstOrDefault();
                if (existingCompany != null)
                    throw new BadHttpRequestException("Company with this name already exists. Please join the existing company or use a different name.");

                // Create new company
                var company = new Company
                {
                    Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
                    CompanyName = request.Company.CompanyName,
                    CompanyCode = request.Company.CompanyCode,
                    Description = request.Company.Description,
                    Email = request.Company.Email,
                    PhoneNumber = request.Company.PhoneNumber,
                    Address = request.Company.Address,
                    City = request.Company.City,
                    State = request.Company.State,
                    Country = request.Company.Country,
                    PostalCode = request.Company.PostalCode,
                    GSTNumber = request.Company.GSTNumber,
                    PANNumber = request.Company.PANNumber,
                    RegistrationNumber = request.Company.RegistrationNumber,
                    isActive = true,
                    isDeleted = false,
                    addedOn = DateTime.Now
                };

                _db.Company.InsertOne(company);
                companyId = company.Id;
                isCompanyOwner = true; // First user is the owner
            }
            else
            {
                throw new BadHttpRequestException("Company information is required. Please provide CompanyName/CompanyCode to join an existing company, or Company object to create a new company.");
            }

            if (string.IsNullOrEmpty(companyId))
                throw new BadHttpRequestException("Unable to determine company. Please provide valid company information.");

            // Create user with CompanyId
            var (hash, salt) = PasswordHasher.HashPassword(request.Password);
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Username = request.Username ?? request.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                PhoneNumber = request.PhoneNumber,
                Role = isCompanyOwner ? UserRole.Admin : UserRole.User, // First user is Admin, others are User
                Status = UserStatus.Active,
                CompanyId = companyId, // REQUIRED - user must have a company
                isActive = true,
                isDeleted = false,
                addedOn = DateTime.Now
            };

            _blUser.Insert(user);

            // Ensure user.Id is set after insertion
            if (string.IsNullOrEmpty(user.Id))
                throw new InvalidOperationException("User ID was not generated after insertion");

            // If this is the company owner, set the user as the company owner
            if (isCompanyOwner && !string.IsNullOrEmpty(user.Id))
            {
                var company = _db.Company.Find(c => c.Id == companyId).FirstOrDefault();
                if (company != null && !string.IsNullOrEmpty(user.Id))
                {
                    company.UserId = user.Id;
                    _db.Company.ReplaceOne(c => c.Id == companyId, company);
                }
            }

            var token = _jwtService.GenerateToken(user.Id!, user.Email, new List<string> { user.Role.ToString() }, user.CompanyId);
            return new RegisterResponse { Message = isCompanyOwner ? "User and company registered successfully" : "User registered successfully and joined company", Token = token };
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public LoginResponse Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                throw new BadHttpRequestException("Email and password are required");

            var user = _db.User.Find(u => u.Email == request.Email && u.isActive && !u.isDeleted).FirstOrDefault();
            if (user == null)
                throw new UnauthorizedAccessException("Invalid Email");

            if (string.IsNullOrEmpty(user.Id))
                throw new UnauthorizedAccessException("User ID is missing");

            if (!PasswordHasher.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedAccessException("Invalid Password");

            if (user.Status != UserStatus.Active)
                throw new UnauthorizedAccessException("Account is not active");

            // VALIDATION: Ensure user has a CompanyId assigned
            if (string.IsNullOrEmpty(user.CompanyId))
                throw new UnauthorizedAccessException("User is not assigned to any company. Please contact support.");

            // VALIDATION: Ensure the company exists and is active
            var company = _db.Company.Find(c => c.Id == user.CompanyId && c.isActive && !c.isDeleted).FirstOrDefault();
            if (company == null)
                throw new UnauthorizedAccessException("Your company account is not active. Please contact support.");

            // Update last login
            user.LastLoginDate = DateTime.Now;
            var remoteIp = HttpContext.Connection.RemoteIpAddress;
            user.LastLoginIP = remoteIp != null ? remoteIp.ToString() : null;
            _db.User.ReplaceOne(u => u.Id == user.Id, user);

            var token = _jwtService.GenerateToken(user.Id!, user.Email, new List<string> { user.Role.ToString() }, user.CompanyId);
            return new LoginResponse
            {
                Token = token,
                User = new UserInfo
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Username = user.Username,
                    Role = user.Role,
                    Status = user.Status,
                    CompanyId = user.CompanyId // Include CompanyId in response
                }
            };
        }

        [HttpGet("me")]
        public UserInfo GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Unauthorized");

            var user = _blUser.GetById(userId);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            return new UserInfo
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username,
                PhoneNumber = user.PhoneNumber,
                ProfilePicture = user.ProfilePicture,
                Role = user.Role,
                Status = user.Status,
                CompanyId = user.CompanyId,
                DivisionId = user.DivisionId
            };
        }

        [HttpGet]
        public List<UserListResponse> GetAllUsers()
        {
            // Get user's CompanyId from token or database
            var userCompanyId = User.FindFirst("CompanyId")?.Value;
            if (string.IsNullOrEmpty(userCompanyId) && !string.IsNullOrEmpty(User.FindFirst(ClaimTypes.NameIdentifier)?.Value))
            {
                var currentUser = _db.User.Find(u => u.Id == User.FindFirst(ClaimTypes.NameIdentifier).Value && u.isActive && !u.isDeleted).FirstOrDefault();
                userCompanyId = currentUser?.CompanyId;
            }

            if (string.IsNullOrEmpty(userCompanyId))
                throw new UnauthorizedAccessException("User CompanyId not found. Please ensure you are logged in and have a CompanyId assigned.");

            // Only return users from the same company
            var users = _db.User.Find(u => u.CompanyId == userCompanyId && u.isActive && !u.isDeleted).ToList();
            return users.Select(u => new UserListResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Username = u.Username,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role,
                Status = u.Status,
                CompanyId = u.CompanyId
            }).ToList();
        }

        [HttpGet("{id}")]
        public UserInfo GetUserById(string id)
        {
            var user = _blUser.GetById(id);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            return new UserInfo
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username,
                PhoneNumber = user.PhoneNumber,
                ProfilePicture = user.ProfilePicture,
                Role = user.Role,
                Status = user.Status,
                CompanyId = user.CompanyId,
                DivisionId = user.DivisionId
            };
        }

        [HttpPut("{id}")]
        public MessageResponse UpdateUser(string id, [FromBody] UpdateUserRequest request)
        {
            var user = _blUser.GetById(id);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            if (!string.IsNullOrEmpty(request.FirstName))
                user.FirstName = request.FirstName;
            if (!string.IsNullOrEmpty(request.LastName))
                user.LastName = request.LastName;
            if (request.PhoneNumber != null)
                user.PhoneNumber = request.PhoneNumber;
            if (request.ProfilePicture != null)
                user.ProfilePicture = request.ProfilePicture;

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            user.modifiedById = userIdClaim != null ? userIdClaim.Value : null;
            user.modifiedOn = DateTime.Now;

            _db.User.ReplaceOne(u => u.Id == id, user);
            return new MessageResponse { Message = "User updated successfully" };
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteUser(string id)
        {
            var user = _blUser.GetById(id);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            user.isDeleted = true;
            user.isActive = false;
            user.deletedById = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            user.deletedOn = DateTime.Now;

            _db.User.ReplaceOne(u => u.Id == id, user);
            return new MessageResponse { Message = "User deleted successfully" };
        }

        [HttpPost("setup-company")]
        public RegisterResponse SetupCompany([FromBody] CompanyRegistrationInfo companyInfo)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Unauthorized");

            var user = _blUser.GetById(userId);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            // Check if user already has a company
            if (!string.IsNullOrEmpty(user.CompanyId))
                throw new BadHttpRequestException("User already has a company assigned. Please contact support to change company.");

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
                UserId = userId, // Set user as company owner
                isActive = true,
                isDeleted = false,
                addedById = userId,
                addedOn = DateTime.Now
            };

            _db.Company.InsertOne(company);

            // Assign company to user
            user.CompanyId = company.Id;
            user.modifiedById = userId;
            user.modifiedOn = DateTime.Now;
            _db.User.ReplaceOne(u => u.Id == userId, user);

            // Generate new token with CompanyId
            var token = _jwtService.GenerateToken(user.Id, user.Email, new List<string> { user.Role.ToString() }, user.CompanyId);
            return new RegisterResponse { Message = "Company setup successfully", Token = token };
        }
    }
}
