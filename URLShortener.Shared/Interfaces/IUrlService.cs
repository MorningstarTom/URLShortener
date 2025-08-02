using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using URLShortener.Shared.DTOs;

namespace URLShortener.Shared.Interfaces
{
    /// <summary>
    /// Interface defining the contract for URL shortening operations
    /// </summary>
    public interface IUrlService
    {
        /// <summary>
        /// Creates a new shortened URL
        /// </summary>
        /// <param name="request">The URL creation request</param>
        /// <returns>The created URL information</returns>
        Task<UrlResponse> CreateShortUrlAsync(CreateUrlRequest request);
        /// <summary>
        /// Retrieves the original URL by short code and increments click count
        /// </summary>
        /// <param name="shortCode">The short code to look up</param>
        /// <returns>The original URL if found and active</returns>
        Task<string?> GetOriginalUrlAsync(string shortCode);
        /// <summary>
        /// Gets URL information by short code without incrementing click count
        /// </summary>
        /// <param name="shortCode">The short code to look up</param>
        /// <returns>URL information if found</returns>
        Task<UrlResponse?> GetUrlInfoAsync(string shortCode);
        /// <summary>
        /// Gets all URLs created by a specific user
        /// </summary>
        /// <param name="userId">The user's ID</param>
        /// <returns>List of URLs created by the user</returns>
        Task<List<UrlResponse>> GetUserUrlsAsync(int userId);
        /// <summary>
        /// Checks if a short code is available for use
        /// </summary>
        /// <param name="shortCode">The short code to check</param>
        /// <returns>True if available, false if taken</returns>
        Task<bool> IsShortCodeAvailableAsync(string shortCode);
        /// <summary>
        /// Updates an existing URL (e.g., change title, expiration)
        /// </summary>
        /// <param name="id">URL ID to update</param>
        /// <param name="request">Updated URL information</param>
        /// <returns>Updated URL information</returns>
        Task<UrlResponse?> UpdateUrlAsync(int id, CreateUrlRequest request);
        /// <summary>
        /// Soft deletes a URL (sets IsActive to false)
        /// </summary>
        /// <param name="id">URL ID to delete</param>
        /// <param name="userId">User requesting the deletion (for authorization)</param>
        /// <returns>True if deleted successfully</returns>
        Task<bool> DeleteUrlAsync(int id, int? userId);
    }
}
