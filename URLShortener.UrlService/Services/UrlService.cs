using Microsoft.EntityFrameworkCore;
using URLShortener.Shared.DTOs;
using URLShortener.Shared.Interfaces;
using URLShortener.Shared.Models;
using URLShortener.UrlService.Data;

namespace URLShortener.UrlService.Services
{
    /// <summary>
    /// Implementation of URL shortening operations
    /// </summary>
    public class UrlService : IUrlService
    {
        private readonly UrlDbContext _context;
        private readonly ILogger<UrlService> _logger;
        private readonly Random _random;
        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="context">Database context</param>
        /// <param name="logger">Logger for diagnostics</param>
        public UrlService(UrlDbContext context, ILogger<UrlService> logger)
        {
            _context = context;
            _logger = logger;
            _random = new Random();
        }

        /// <summary>
        /// Creates a new shortened URL
        /// </summary>
        public async Task<UrlResponse> CreateShortUrlAsync(CreateUrlRequest request)
        {
            _logger.LogInformation("Creating short URL for: {OriginalUrl}", request.OriginalUrl);
            try
            {
                // Generate short code (use custom or generate new one)
                string shortCode;
                if (!string.IsNullOrEmpty(request.CustomShortCode))
                {
                    // Check if custom short code is available
                    if (!await IsShortCodeAvailableAsync(request.CustomShortCode))
                    {
                        throw new InvalidOperationException($"Short code '{request.CustomShortCode}' is already taken");
                    }
                    shortCode = request.CustomShortCode;
                }
                else
                {
                    // Generate a unique short code
                    shortCode = await GenerateUniqueShortCodeAsync();
                }
                // Create URL entity
                var urlEntity = new UrlEntity
                {
                    OriginalUrl = request.OriginalUrl,
                    ShortCode = shortCode,
                    Title = request.Title,
                    UserId = request.UserId,
                    ExpiresAt = request.ExpiresAt,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                // Save to database
                _context.Urls.Add(urlEntity);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Created short URL with code: {ShortCode}", shortCode);
                // Return response
                return MapToResponse(urlEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating short URL for: {OriginalUrl}", request.OriginalUrl);
                throw;
            }
        }
        /// <summary>
        /// Gets the original URL and increments click count
        /// </summary>
        public async Task<string?> GetOriginalUrlAsync(string shortCode)
        {
            _logger.LogInformation("Getting original URL for short code: {ShortCode}", shortCode);
            try
            {
                var urlEntity = await _context.Urls
                    .Where(u => u.ShortCode == shortCode && u.IsActive)
                    .FirstOrDefaultAsync();
                if (urlEntity == null)
                {
                    _logger.LogWarning("Short code not found: {ShortCode}", shortCode);
                    return null;
                }
                // Check if URL has expired
                if (urlEntity.ExpiresAt.HasValue && urlEntity.ExpiresAt.Value < DateTime.UtcNow)
                {
                    _logger.LogWarning("Short code expired: {ShortCode}", shortCode);
                    return null;
                }
                // Increment click count and update last accessed time
                urlEntity.ClickCount++;
                urlEntity.LastAccessedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                _logger.LogInformation("Redirecting {ShortCode} to {OriginalUrl}, clicks: {ClickCount}",
                    shortCode, urlEntity.OriginalUrl, urlEntity.ClickCount);
                return urlEntity.OriginalUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting original URL for: {ShortCode}", shortCode);
                throw;
            }
        }
        /// <summary>
        /// Gets URL information without incrementing click count
        /// </summary>
        public async Task<UrlResponse?> GetUrlInfoAsync(string shortCode)
        {
            var urlEntity = await _context.Urls
                .Where(u => u.ShortCode == shortCode && u.IsActive)
                .FirstOrDefaultAsync();

            return urlEntity != null ? MapToResponse(urlEntity) : null;
        }
        /// <summary>
        /// Gets all URLs created by a specific user
        /// </summary>
        public async Task<List<UrlResponse>> GetUserUrlsAsync(int userId)
        {
            var urls = await _context.Urls
                .Where(u => u.UserId == userId && u.IsActive)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return urls.Select(MapToResponse).ToList();
        }
        /// <summary>
        /// Checks if a short code is available for use
        /// </summary>
        public async Task<bool> IsShortCodeAvailableAsync(string shortCode)
        {
            return !await _context.Urls
                .AnyAsync(u => u.ShortCode == shortCode);
        }
        /// <summary>
        /// Updates an existing URL
        /// </summary>
        public async Task<UrlResponse?> UpdateUrlAsync(int id, CreateUrlRequest request)
        {
            var urlEntity = await _context.Urls.FindAsync(id);
            if (urlEntity == null || !urlEntity.IsActive)
                return null;
            // Update allowed fields
            urlEntity.Title = request.Title;
            urlEntity.ExpiresAt = request.ExpiresAt;

            await _context.SaveChangesAsync();
            return MapToResponse(urlEntity);
        }
        /// <summary>
        /// Soft deletes a URL
        /// </summary>
        public async Task<bool> DeleteUrlAsync(int id, int? userId)
        {
            var urlEntity = await _context.Urls.FindAsync(id);
            if (urlEntity == null)
                return false;
            // Check authorization - users can only delete their own URLs
            if (userId.HasValue && urlEntity.UserId != userId.Value)
                return false;
            urlEntity.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
        /// <summary>
        /// Generates a unique short code
        /// </summary>
        private async Task<string> GenerateUniqueShortCodeAsync()
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            const int codeLength = 6;
            string shortCode;
            int attempts = 0;
            const int maxAttempts = 10;
            do
            {
                shortCode = new string(Enumerable.Repeat(chars, codeLength)
                    .Select(s => s[_random.Next(s.Length)]).ToArray());
                attempts++;
            }
            while (!await IsShortCodeAvailableAsync(shortCode) && attempts < maxAttempts);
            if (attempts >= maxAttempts)
            {
                throw new InvalidOperationException("Unable to generate unique short code after maximum attempts");
            }
            return shortCode;
        }
        /// <summary>
        /// Maps URL entity to response DTO
        /// </summary>
        private UrlResponse MapToResponse(UrlEntity entity)
        {
            return new UrlResponse
            {
                Id = entity.Id,
                OriginalUrl = entity.OriginalUrl,
                ShortCode = entity.ShortCode,
                ShortUrl = $"https://short.ly/{entity.ShortCode}", // You'll configure the actual domain
                Title = entity.Title,
                CreatedAt = entity.CreatedAt,
                ClickCount = entity.ClickCount,
                ExpiresAt = entity.ExpiresAt,
                LastAccessedAt = entity.LastAccessedAt,
                IsActive = entity.IsActive,
                UserId = entity.UserId
            };
        }
    }
}
