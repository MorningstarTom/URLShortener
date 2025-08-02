using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace URLShortener.Shared.DTOs
{
    /// <summary>
    /// Response model containing user information
    /// </summary>
    public class UserResponse
    {
        /// <summary>
        /// Unique identifier for the user
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// User's email address
        /// </summary>
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// User's display name
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// User's role (e.g., "User", "Admin")
        /// </summary>
        public string Role { get; set; } = string.Empty;
        /// <summary>
        /// When the user account was created
        /// </summary>
        public DateTime CreatedAt { get; set; }
        /// <summary>
        /// When the user last logged in
        /// </summary>
        public DateTime? LastLoginAt { get; set; }
        /// <summary>
        /// Whether the user account is active
        /// </summary>
        public bool IsActive { get; set; }
        /// <summary>
        /// List of URLs created by this user (optional, loaded on demand)
        /// </summary>
        public List<UrlResponse>? Urls { get; set; }
    }
}
