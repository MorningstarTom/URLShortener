using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using URLShortener.Shared.DTOs;
using URLShortener.Shared.Interfaces;

namespace URLShortener.UrlService.Controllers
{
    /// <summary>
    /// API controller for URL shortening operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UrlsController : ControllerBase
    {
        private readonly IUrlService _urlService;
        private readonly ILogger<UrlsController> _logger;
        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="urlService">URL service implementation</param>
        /// <param name="logger">Logger for diagnostics</param>
        public UrlsController(IUrlService urlService, ILogger<UrlsController> logger)
        {
            _urlService = urlService;
            _logger = logger;
        }
        /// <summary>
        /// Creates a new shortened URL
        /// </summary>
        /// <param name="request">URL creation request</param>
        /// <returns>Created URL information</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UrlResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<UrlResponse>), 400)]
        [ProducesResponseType(typeof(ApiResponse<UrlResponse>), 500)]
        public async Task<IActionResult> CreateShortUrl([FromBody] CreateUrlRequest request)
        {
            try
            {
                _logger.LogInformation("Creating short URL for: {OriginalUrl}", request.OriginalUrl);
                // Validate model state
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<UrlResponse>.ValidationErrorResponse(errors));
                }
                // Create the shortened URL
                var result = await _urlService.CreateShortUrlAsync(request);
                return Ok(ApiResponse<UrlResponse>.SuccessResponse(result, 201));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation when creating URL");
                return BadRequest(ApiResponse<UrlResponse>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating short URL");
                return StatusCode(500, ApiResponse<UrlResponse>.ErrorResponse("An error occurred while creating the short URL"));
            }
        }
        /// <summary>
        /// Redirects to the original URL based on short code
        /// </summary>
        /// <param name="shortCode">The short code to look up</param>
        /// <returns>Redirect to original URL</returns>
        [HttpGet("{shortCode}")]
        [ProducesResponseType(302)] // Redirect
        [ProducesResponseType(404)] // Not found
        public async Task<IActionResult> RedirectToOriginalUrl([FromRoute] string shortCode)
        {
            try
            {
                _logger.LogInformation("Redirecting short code: {ShortCode}", shortCode);
                var originalUrl = await _urlService.GetOriginalUrlAsync(shortCode);
                if (originalUrl == null)
                {
                    _logger.LogWarning("Short code not found: {ShortCode}", shortCode);
                    return NotFound($"Short URL '{shortCode}' not found or has expired");
                }
                // Perform redirect
                return Redirect(originalUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error redirecting short code: {ShortCode}", shortCode);
                return StatusCode(500, "An error occurred while processing the redirect");
            }
        }
        /// <summary>
        /// Gets URL information without redirecting
        /// </summary>
        /// <param name="shortCode">The short code to look up</param>
        /// <returns>URL information</returns>
        [HttpGet("{shortCode}/info")]
        [ProducesResponseType(typeof(ApiResponse<UrlResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<UrlResponse>), 404)]
        public async Task<IActionResult> GetUrlInfo([FromRoute] string shortCode)
        {
            try
            {
                var urlInfo = await _urlService.GetUrlInfoAsync(shortCode);
                if (urlInfo == null)
                {
                    return NotFound(ApiResponse<UrlResponse>.ErrorResponse("URL not found", 404));
                }
                return Ok(ApiResponse<UrlResponse>.SuccessResponse(urlInfo));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting URL info for: {ShortCode}", shortCode);
                return StatusCode(500, ApiResponse<UrlResponse>.ErrorResponse("An error occurred while retrieving URL information"));
            }
        }
        /// <summary>
        /// Gets all URLs created by a specific user
        /// </summary>
        /// <param name="userId">The user's ID</param>
        /// <returns>List of user's URLs</returns>
        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(ApiResponse<List<UrlResponse>>), 200)]
        public async Task<IActionResult> GetUserUrls([FromRoute] int userId)
        {
            try
            {
                var urls = await _urlService.GetUserUrlsAsync(userId);
                return Ok(ApiResponse<List<UrlResponse>>.SuccessResponse(urls));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting URLs for user: {UserId}", userId);
                return StatusCode(500, ApiResponse<List<UrlResponse>>.ErrorResponse("An error occurred while retrieving user URLs"));
            }
        }
        /// <summary>
        /// Checks if a short code is available
        /// </summary>
        /// <param name="shortCode">Short code to check</param>
        /// <returns>Availability status</returns>
        [HttpGet("check/{shortCode}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        public async Task<IActionResult> CheckShortCodeAvailability([FromRoute] string shortCode)
        {
            try
            {
                var isAvailable = await _urlService.IsShortCodeAvailableAsync(shortCode);
                return Ok(ApiResponse<bool>.SuccessResponse(isAvailable));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking short code availability: {ShortCode}", shortCode);
                return StatusCode(500, ApiResponse<bool>.ErrorResponse("An error occurred while checking availability"));
            }
        }
        /// <summary>
        /// Updates an existing URL
        /// </summary>
        /// <param name="id">URL ID to update</param>
        /// <param name="request">Updated URL information</param>
        /// <returns>Updated URL information</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UrlResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<UrlResponse>), 404)]
        [ProducesResponseType(typeof(ApiResponse<UrlResponse>), 400)]
        public async Task<IActionResult> UpdateUrl([FromRoute] int id, [FromBody] CreateUrlRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<UrlResponse>.ValidationErrorResponse(errors));
                }
                var result = await _urlService.UpdateUrlAsync(id, request);
                if (result == null)
                {
                    return NotFound(ApiResponse<UrlResponse>.ErrorResponse("URL not found", 404));
                }
                return Ok(ApiResponse<UrlResponse>.SuccessResponse(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating URL: {Id}", id);
                return StatusCode(500, ApiResponse<UrlResponse>.ErrorResponse("An error occurred while updating the URL"));
            }
        }
        /// <summary>
        /// Deletes a URL (soft delete)
        /// </summary>
        /// <param name="id">URL ID to delete</param>
        /// <param name="userId">User ID for authorization</param>
        /// <returns>Success status</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiResponse<bool>), 404)]
        public async Task<IActionResult> DeleteUrl([FromRoute] int id, [FromQuery] int? userId = null)
        {
            try
            {
                var result = await _urlService.DeleteUrlAsync(id, userId);
                if (!result)
                {
                    return NotFound(ApiResponse<bool>.ErrorResponse("URL not found or unauthorized", 404));
                }
                return Ok(ApiResponse<bool>.SuccessResponse(true));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting URL: {Id}", id);
                return StatusCode(500, ApiResponse<bool>.ErrorResponse("An error occurred while deleting the URL"));
            }
        }
    }
}
