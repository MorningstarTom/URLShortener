using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace URLShortener.Shared.Models
{
    /// <summary>
    /// Represents a URL mapping entity in the database
    /// </summary>
    public class UrlEntity
    {
        /// <summary>
        /// Unique identifier for the URL record
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// The original long URL provided by the user
        /// </summary>
        [Required]
        [MaxLength(2048)] // Maximum URL length supported by most browsers
        public string OriginalUrl { get; set; } = string.Empty;
        /// <summary>
        /// The generated short code (e.g., "abc123")
        /// </summary>
        [Required]
        [MaxLength(10)]
        public string ShortCode { get; set; } = string.Empty;
        /// <summary>
        /// User ID who created this short URL (nullable for anonymous users)
        /// </summary>
        public int? UserId { get; set; }
        /// <summary>
        /// Timestamp when the URL was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        /// <summary>
        /// Timestamp when the URL was last accessed
        /// </summary>
        public DateTime? LastAccessedAt { get; set; }
        /// <summary>
        /// Number of times this short URL has been clicked
        /// </summary>
        public int ClickCount { get; set; } = 0;
        /// <summary>
        /// Optional expiration date for the short URL
        /// </summary>
        public DateTime? ExpiresAt { get; set; }
        /// <summary>
        /// Whether the URL is active (soft delete capability)
        /// </summary>
        public bool IsActive { get; set; } = true;
        /// <summary>
        /// Optional title or description for the URL
        /// </summary>
        [MaxLength(200)]
        public string? Title { get; set; }
    }
}
