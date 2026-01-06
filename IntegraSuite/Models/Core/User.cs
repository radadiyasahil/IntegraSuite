using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Core
{
    /// <summary>
    /// User model for authentication and authorization
    /// </summary>
    public class User : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // ========== Basic Information ==========
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; } // Unique identifier for login
        public string? PhoneNumber { get; set; }
        public string? ProfilePicture { get; set; }

        // ========== Authentication ==========
        public string Username { get; set; } // Unique username for login
        public string PasswordHash { get; set; } // Hashed password
        public string PasswordSalt { get; set; } // Salt for password hashing

        // ========== Authorization ==========
        public UserRole Role { get; set; } = UserRole.User;
        public UserStatus Status { get; set; } = UserStatus.PendingVerification;

        // ========== Company/Organization Reference ==========
        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompanyId { get; set; } // Reference to Company collection
        
        // ========== Division/Branch Reference ==========
        [BsonRepresentation(BsonType.ObjectId)]
        public string? DivisionId { get; set; } // Reference to Division collection (assign user to branch)

        // ========== Subscription Reference ==========
        [BsonRepresentation(BsonType.ObjectId)]
        public string? SubscriptionId { get; set; } // Reference to Subscription collection

        // ========== Login Tracking ==========
        public DateTime? LastLoginDate { get; set; }
        public string? LastLoginIP { get; set; }
    }

    /// <summary>
    /// Refresh token model for JWT token refresh
    /// </summary>
    public class RefreshToken
    {
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedByIP { get; set; }
        public bool IsRevoked { get; set; } = false;
        public DateTime? RevokedAt { get; set; }
        public string? RevokedByIP { get; set; }
    }

    /// <summary>
    /// Model for authentication response with JWT token and user information
    /// </summary>
    public class AuthResponse
    {
        // JWT Token
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime AccessTokenExpiry { get; set; }
        public DateTime RefreshTokenExpiry { get; set; }

        // User Information
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }

        // Additional Information
        public string? CompanyId { get; set; }
        public string? SubscriptionId { get; set; }

        // Token Type
        public string TokenType { get; set; } = "Bearer";
    }
}

