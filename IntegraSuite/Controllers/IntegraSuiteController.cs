using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Security.Claims;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [ApiController]
    [Authorize]
    public abstract class IntegraSuiteController : ControllerBase
    {
        /// <summary>
        /// Gets the current logged-in user ID from JWT token claims
        /// </summary>
        protected string? UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        /// <summary>
        /// Gets the current logged-in user email from JWT token claims
        /// </summary>
        protected string? UserEmail => User.FindFirst(ClaimTypes.Email)?.Value;

        /// <summary>
        /// Gets the current logged-in user's CompanyId from JWT token claims
        /// </summary>
        protected string? UserCompanyId => User.FindFirst("CompanyId")?.Value;

        /// <summary>
        /// Sets the audit fields for creation (addedById, addedOn)
        /// </summary>
        protected void SetCreatedAuditFields<T>(T entity) where T : Models.DefaultProperty
        {
            entity.addedById = UserId;
            entity.addedOn = DateTime.Now;
            entity.isActive = true;
            entity.isDeleted = false;
        }

        /// <summary>
        /// Sets the audit fields for update (modifiedById, modifiedOn)
        /// </summary>
        protected void SetModifiedAuditFields<T>(T entity) where T : Models.DefaultProperty
        {
            entity.modifiedById = UserId;
            entity.modifiedOn = DateTime.Now;
        }

        /// <summary>
        /// Sets the audit fields for deletion (deletedById, deletedOn)
        /// </summary>
        protected void SetDeletedAuditFields<T>(T entity) where T : Models.DefaultProperty
        {
            entity.deletedById = UserId;
            entity.deletedOn = DateTime.Now;
            entity.isDeleted = true;
            entity.isActive = false;
        }

        /// <summary>
        /// Validates that the user can only access their own company's data
        /// </summary>
        protected void ValidateCompanyAccess(string? entityCompanyId, IntegraSuite.Models.IntegraSuiteDbContext? db = null)
        {
            var userCompanyId = UserCompanyId;
            
            // If not in token, get from database
            if (string.IsNullOrEmpty(userCompanyId) && db != null && !string.IsNullOrEmpty(UserId))
            {
                var user = db.User.Find(u => u.Id == UserId && u.isActive && !u.isDeleted).FirstOrDefault();
                userCompanyId = user?.CompanyId;
            }
            
            if (string.IsNullOrEmpty(userCompanyId))
                throw new UnauthorizedAccessException("User CompanyId not found. Please ensure you are logged in and have a CompanyId assigned.");
            
            // If entity has a CompanyId, it must match the user's CompanyId
            if (!string.IsNullOrEmpty(entityCompanyId) && entityCompanyId != userCompanyId)
                throw new UnauthorizedAccessException("Access denied. You can only access data from your own company.");
        }

        /// <summary>
        /// Sets CompanyId from logged-in user if not already set, and validates company access
        /// </summary>
        protected void SetCompanyIdIfNotSet<T>(T entity, IntegraSuite.Models.IntegraSuiteDbContext? db = null) where T : class
        {
            var companyIdProperty = typeof(T).GetProperty("CompanyId");
            if (companyIdProperty != null)
            {
                var currentValue = companyIdProperty.GetValue(entity) as string;
                
                // Get user's CompanyId
                var userCompanyId = UserCompanyId;
                if (string.IsNullOrEmpty(userCompanyId) && db != null && !string.IsNullOrEmpty(UserId))
                {
                    var user = db.User.Find(u => u.Id == UserId && u.isActive && !u.isDeleted).FirstOrDefault();
                    userCompanyId = user?.CompanyId;
                }
                
                if (string.IsNullOrEmpty(userCompanyId))
                    throw new UnauthorizedAccessException("User CompanyId not found. Please ensure you are logged in and have a CompanyId assigned.");
                
                // SECURITY: If CompanyId is already set, validate it matches user's company
                if (!string.IsNullOrEmpty(currentValue))
                {
                    if (currentValue != userCompanyId)
                        throw new UnauthorizedAccessException("Access denied. You can only create/modify data for your own company.");
                }
                else
                {
                    // Set to user's CompanyId
                    companyIdProperty.SetValue(entity, userCompanyId);
                }
            }
        }
    }
}

