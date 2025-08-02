using Microsoft.AspNetCore.Mvc;
using URLShortener.Shared.DTOs;
using URLShortener.Shared.Interfaces;

namespace URLShortener.UserService.Controllers
{
    /// <summary>
    /// API controller for user management operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="userService">User service implementation</param>
        /// <param name="logger">Logger for diagnostics</param>
        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Registers a new user account
        /// </summary>
        /// <param name="request">User registration request</param>
        /// <returns>Created user information</returns>
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 201)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 400)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 500)]
        public async Task<IActionResult> RegisterUser([FromBody] CreateUserRequest request)
        {
            try
            {
                _logger.LogInformation("User registration attempt for email: {Email}", request.Email);

                // Validate model state
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<UserResponse>.ValidationErrorResponse(errors));
                }

                // Create the user
                var result = await _userService.CreateUserAsync(request);

                _logger.LogInformation("User registered successfully with ID: {UserId}", result.Id);
                return Created($"/api/users/{result.Id}", ApiResponse<UserResponse>.SuccessResponse(result, 201));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Registration failed - invalid operation");
                return BadRequest(ApiResponse<UserResponse>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration");
                return StatusCode(500, ApiResponse<UserResponse>.ErrorResponse("An error occurred during registration"));
            }
        }

        /// <summary>
        /// Authenticates a user (login)
        /// </summary>
        /// <param name="request">Login credentials (using CreateUserRequest, only Email and Password used)</param>
        /// <returns>User information if authentication successful</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 401)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 400)]
        public async Task<IActionResult> LoginUser([FromBody] CreateUserRequest request)
        {
            try
            {
                _logger.LogInformation("Login attempt for email: {Email}", request.Email);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<UserResponse>.ValidationErrorResponse(errors));
                }

                var result = await _userService.AuthenticateAsync(request.Email, request.Password);

                if (result == null)
                {
                    _logger.LogWarning("Login failed for email: {Email}", request.Email);
                    return Unauthorized(ApiResponse<UserResponse>.ErrorResponse("Invalid email or password", 401));
                }

                _logger.LogInformation("User logged in successfully: {UserId}", result.Id);
                return Ok(ApiResponse<UserResponse>.SuccessResponse(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user login");
                return StatusCode(500, ApiResponse<UserResponse>.ErrorResponse("An error occurred during login"));
            }
        }

        /// <summary>
        /// Gets user information by ID
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>User information</returns>
        [HttpGet("{userId}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 404)]
        public async Task<IActionResult> GetUser([FromRoute] int userId)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(userId);

                if (user == null)
                {
                    return NotFound(ApiResponse<UserResponse>.ErrorResponse("User not found", 404));
                }

                return Ok(ApiResponse<UserResponse>.SuccessResponse(user));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user: {UserId}", userId);
                return StatusCode(500, ApiResponse<UserResponse>.ErrorResponse("An error occurred while retrieving user information"));
            }
        }

        /// <summary>
        /// Updates user information (name and email)
        /// </summary>
        /// <param name="userId">User ID to update</param>
        /// <param name="request">Updated user information (using CreateUserRequest, only Name and Email used)</param>
        /// <returns>Updated user information</returns>
        [HttpPut("{userId}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 404)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 400)]
        public async Task<IActionResult> UpdateUser([FromRoute] int userId, [FromBody] CreateUserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<UserResponse>.ValidationErrorResponse(errors));
                }

                var result = await _userService.UpdateUserAsync(userId, request.Name, request.Email);

                if (result == null)
                {
                    return NotFound(ApiResponse<UserResponse>.ErrorResponse("User not found", 404));
                }

                _logger.LogInformation("User updated successfully: {UserId}", userId);
                return Ok(ApiResponse<UserResponse>.SuccessResponse(result));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Update failed - invalid operation for user: {UserId}", userId);
                return BadRequest(ApiResponse<UserResponse>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user: {UserId}", userId);
                return StatusCode(500, ApiResponse<UserResponse>.ErrorResponse("An error occurred while updating user information"));
            }
        }

        /// <summary>
        /// Checks if an email address is available
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <returns>Availability status</returns>
        [HttpGet("check-email")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        public async Task<IActionResult> CheckEmailAvailability([FromQuery] string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest(ApiResponse<bool>.ErrorResponse("Email parameter is required", 400));
                }

                var isAvailable = await _userService.IsEmailAvailableAsync(email);
                return Ok(ApiResponse<bool>.SuccessResponse(isAvailable));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking email availability: {Email}", email);
                return StatusCode(500, ApiResponse<bool>.ErrorResponse("An error occurred while checking email availability"));
            }
        }

        /// <summary>
        /// Deactivates a user account (soft delete)
        /// </summary>
        /// <param name="userId">User ID to deactivate</param>
        /// <returns>Success status</returns>
        [HttpDelete("{userId}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiResponse<bool>), 404)]
        public async Task<IActionResult> DeactivateUser([FromRoute] int userId)
        {
            try
            {
                var result = await _userService.DeactivateUserAsync(userId);

                if (!result)
                {
                    return NotFound(ApiResponse<bool>.ErrorResponse("User not found", 404));
                }

                _logger.LogInformation("User deactivated successfully: {UserId}", userId);
                return Ok(ApiResponse<bool>.SuccessResponse(true));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating user: {UserId}", userId);
                return StatusCode(500, ApiResponse<bool>.ErrorResponse("An error occurred while deactivating user"));
            }
        }

        /// <summary>
        /// Gets user information by email (for internal service calls)
        /// </summary>
        /// <param name="email">User email</param>
        /// <returns>User information</returns>
        [HttpGet("by-email")]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), 404)]
        public async Task<IActionResult> GetUserByEmail([FromQuery] string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest(ApiResponse<UserResponse>.ErrorResponse("Email parameter is required", 400));
                }

                var user = await _userService.GetUserByEmailAsync(email);

                if (user == null)
                {
                    return NotFound(ApiResponse<UserResponse>.ErrorResponse("User not found", 404));
                }

                return Ok(ApiResponse<UserResponse>.SuccessResponse(user));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email: {Email}", email);
                return StatusCode(500, ApiResponse<UserResponse>.ErrorResponse("An error occurred while retrieving user information"));
            }
        }
    }
}