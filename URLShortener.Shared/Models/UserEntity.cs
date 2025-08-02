using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace URLShortener.Shared.Models
{
    /// <summary>
    /// Represents a user entity in the database
    /// </summary>
    public class UserEntity
    {
        /// <summary>
        /// Unique identifier for the user
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// User's email address (used for login)
        /// </summary>
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// User's display name
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// Hashed password (never store plain text passwords!)
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;
        /// <summary>
        /// Salt used for password hashing (security best practice)
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string PasswordSalt { get; set; } = string.Empty;
        /// <summary>
        /// When the user account was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        /// <summary>
        /// When the user last logged in
        /// </summary>
        public DateTime? LastLoginAt { get; set; }
        /// <summary>
        /// Whether the user account is active
        /// </summary>
        public bool IsActive { get; set; } = true;
        /// <summary>
        /// User's role (e.g., "User", "Admin")
        /// </summary>
        [MaxLength(50)]
        public string Role { get; set; } = "User";
        /// <summary>
        /// Collection of URLs created by this user
        /// Navigation property for Entity Framework
        /// </summary>
        public virtual ICollection<UrlEntity> Urls { get; set; } = new List<UrlEntity>();
    }
}
