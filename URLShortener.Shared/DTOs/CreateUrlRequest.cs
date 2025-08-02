using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace URLShortener.Shared.DTOs
{
    /// <summary>
    /// Request model for creating a new shortened URL
    /// </summary>
    public class CreateUrlRequest
    {
        /// <summary>
        /// The original URL to be shortened
        /// </summary>
        [Required(ErrorMessage = "URL is required")]
        [Url(ErrorMessage = "Please provide a valid URL")]
        [MaxLength(2048, ErrorMessage = "URL cannot exceed 2048 characters")]
        public string OriginalUrl { get; set; } = string.Empty;
        /// <summary>
        /// Optional custom short code (if user wants a specific code)
        /// </summary>
        [MaxLength(10, ErrorMessage = "Custom short code cannot exceed 10 characters")]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Short code can only contain letters and numbers")]
        public string? CustomShortCode { get; set; }
        /// <summary>
        /// Optional title/description for the URL
        /// </summary>
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string? Title { get; set; }
        /// <summary>
        /// Optional expiration date for the short URL
        /// </summary>
        public DateTime? ExpiresAt { get; set; }
        /// <summary>
        /// User ID creating this URL (set by the service, not by the client)
        /// </summary>
        public int? UserId { get; set; }
    }
}
