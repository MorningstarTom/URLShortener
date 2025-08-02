using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using URLShortener.Shared.DTOs;

namespace URLShortener.Shared.Interfaces
{
    /// <summary>
    /// Interface defining the contract for user management operations
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Creates a new user account
        /// </summary>
        /// <param name="request">User registration information</param>
        /// <returns>Created user information</returns>
        Task<UserResponse> CreateUserAsync(CreateUserRequest request);
        /// <summary>
        /// Authenticates a user with email and password
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <param name="password">User's password (plain text)</param>
        /// <returns>User information if authentication successful, null otherwise</returns>
        Task<UserResponse?> AuthenticateAsync(string email, string password);
        /// <summary>
        /// Gets user information by ID
        /// </summary>
        /// <param name="userId">The user's ID</param>
        /// <returns>User information if found</returns>
        Task<UserResponse?> GetUserByIdAsync(int userId);
        /// <summary>
        /// Gets user information by email address
        /// </summary>
        /// <param name="email">The user's email</param>
        /// <returns>User information if found</returns>
        Task<UserResponse?> GetUserByEmailAsync(string email);
        /// <summary>
        /// Updates user information
        /// </summary>
        /// <param name="userId">User ID to update</param>
        /// <param name="name">New display name</param>
        /// <param name="email">New email address</param>
        /// <returns>Updated user information</returns>
        Task<UserResponse?> UpdateUserAsync(int userId, string name, string email);
        /// <summary>
        /// Changes user password
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="currentPassword">Current password for verification</param>
        /// <param name="newPassword">New password</param>
        /// <returns>True if password changed successfully</returns>
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        /// <summary>
        /// Checks if an email address is already in use
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <returns>True if email is available, false if taken</returns>
        Task<bool> IsEmailAvailableAsync(string email);
        /// <summary>
        /// Deactivates a user account (soft delete)
        /// </summary>
        /// <param name="userId">User ID to deactivate</param>
        /// <returns>True if deactivated successfully</returns>
        Task<bool> DeactivateUserAsync(int userId);
        /// <summary>
        /// Updates the user's last login timestamp
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>Task representing the async operation</returns>
        Task UpdateLastLoginAsync(int userId);
    }
}
