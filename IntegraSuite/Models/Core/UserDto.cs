namespace IntegraSuite.Models.Core
{
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string? PhoneNumber { get; set; }
        
        // Option 1: Company information for new company creation during registration
        public CompanyRegistrationInfo? Company { get; set; }
        
        // Option 2: Join existing company by CompanyId
        public string? CompanyId { get; set; }
        
        // Option 3: Join existing company by CompanyName or CompanyCode
        public string? CompanyName { get; set; }
        public string? CompanyCode { get; set; }
        
        // Additional company fields for creating new company when joining by name/code fails
        public string? CompanyDescription { get; set; }
        public string? CompanyEmail { get; set; }
        public string? CompanyPhoneNumber { get; set; }
        public string? CompanyAddress { get; set; }
        public string? CompanyCity { get; set; }
        public string? CompanyState { get; set; }
        public string? CompanyCountry { get; set; }
        public string? CompanyPostalCode { get; set; }
        public string? CompanyGSTNumber { get; set; }
        public string? CompanyPANNumber { get; set; }
        public string? CompanyRegistrationNumber { get; set; }
    }

    public class CompanyRegistrationInfo
    {
        public string CompanyName { get; set; }
        public string? CompanyCode { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? GSTNumber { get; set; }
        public string? PANNumber { get; set; }
        public string? RegistrationNumber { get; set; }
    }

    public class UpdateUserRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfilePicture { get; set; }
    }

    public class RegisterResponse
    {
        public string Message { get; set; }
        public string Token { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; }
        public UserInfo User { get; set; }
    }

    public class UserInfo
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfilePicture { get; set; }
        public string? CompanyId { get; set; }
        public string? DivisionId { get; set; }
    }

    public class UserListResponse
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string? PhoneNumber { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public string? CompanyId { get; set; }
    }

    public class MessageResponse
    {
        public string Message { get; set; }
    }

    public class CompanyExistsResponse
    {
        public bool Exists { get; set; }
        public string? CompanyId { get; set; }
        public string? CompanyName { get; set; }
    }

    public class CompanyInfoResponse
    {
        public string? Id { get; set; }
        public string CompanyName { get; set; }
        public string? CompanyCode { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
    }

    public class CompanyCreateResponse
    {
        public string Message { get; set; }
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
    }
}

