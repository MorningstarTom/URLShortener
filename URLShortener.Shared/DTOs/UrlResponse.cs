using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace URLShortener.Shared.DTOs
{
    /// <summary>
    /// Response model containing shortened URL information
    /// </summary>
    public class UrlResponse
    {
        /// <summary>
        /// Unique identifier for the URL record
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// The original long URL
        /// </summary>
        public string OriginalUrl { get; set; } = string.Empty;
        /// <summary>
        /// The generated short code
        /// </summary>
        public string ShortCode { get; set; } = string.Empty;
        /// <summary>
        /// The complete shortened URL (e.g., "https://short.ly/abc123")
        /// </summary>
        public string ShortUrl { get; set; } = string.Empty;
        /// <summary>
        /// Optional title or description
        /// </summary>
        public string? Title { get; set; }
        /// <summary>
        /// When the URL was created
        /// </summary>
        public DateTime CreatedAt { get; set; }
        /// <summary>
        /// Number of times this URL has been clicked
        /// </summary>
        public int ClickCount { get; set; }

        /// <summary>
        /// When the URL expires (if applicable)
        /// </summary>
        public DateTime? ExpiresAt { get; set; }
        /// <summary>
        /// When the URL was last accessed
        /// </summary>
        public DateTime? LastAccessedAt { get; set; }
        /// <summary>
        /// Whether the URL is currently active
        /// </summary>
        public bool IsActive { get; set; }
        /// <summary>
        /// ID of the user who created this URL (null for anonymous)
        /// </summary>
        public int? UserId { get; set; }
    }
}
