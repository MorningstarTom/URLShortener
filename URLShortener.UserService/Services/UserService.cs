using Microsoft.EntityFrameworkCore;
using URLShortener.Shared.DTOs;
using URLShortener.Shared.Interfaces;
using URLShortener.Shared.Models;
using URLShortener.UserService.Data;

namespace URLShortener.UserService.Services
{
    /// <summary>
    /// Implementation of user-related business logic with Redis caching for Merit level
    /// </summary>
    public class UserService : IUserService
    {
        private readonly UserDbContext _context;
        private readonly ICacheService _cacheService;
        private readonly ILogger<UserService> _logger;

        /// <summary>
        /// Constructor with dependency injection including cache service
        /// </summary>
        /// <param name="context">Database context</param>
        /// <param name="cacheService">Redis cache service for performance</param>
        /// <param name="logger">Logger for diagnostics</param>
        public UserService(UserDbContext context, ICacheService cacheService, ILogger<UserService> logger)
        {
            _context = context;
            _cacheService = cacheService;
            _logger = logger;
        }

        /// <summary>
        /// Creates a new user account with caching
        /// </summary>
        /// <param name="request">User creation request</param>
        /// <returns>Created user information</returns>
        public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
        {
            try
            {
                _logger.LogInformation("Creating new user with email: {Email}", request.Email);

                // Check if user already exists (with cache check first)
                var emailCacheKey = $"user:email:{request.Email.ToLower()}";
                var cachedUser = await _cacheService.GetAsync<UserResponse>(emailCacheKey);

                if (cachedUser != null)
                {
                    throw new InvalidOperationException("A user with this email already exists");
                }

                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

                if (existingUser != null)
                {
                    throw new InvalidOperationException("A user with this email already exists");
                }

                // Generate salt and hash password
                var salt = BCrypt.Net.BCrypt.GenerateSalt(12); // Cost factor of 12 for security
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, salt);

                // Create new user entity
                var userEntity = new UserEntity
                {
                    Email = request.Email.ToLower(), // Store email in lowercase for consistency
                    Name = request.Name,
                    PasswordHash = passwordHash,
                    PasswordSalt = salt,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    Role = "User" // Default role
                };

                // Add to database
                _context.Users.Add(userEntity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully created user with ID: {UserId}", userEntity.Id);

                // Create user response
                var userResponse = new UserResponse
                {
                    Id = userEntity.Id,
                    Email = userEntity.Email,
                    Name = userEntity.Name,
                    CreatedAt = userEntity.CreatedAt,
                    LastLoginAt = userEntity.LastLoginAt,
                    IsActive = userEntity.IsActive,
                    Role = userEntity.Role
                };

                // Cache the new user (30 minutes expiration)
                var userCacheKey = string.Format(CacheKeys.USER_PROFILE, userEntity.Id);
                await _cacheService.SetAsync(userCacheKey, userResponse, TimeSpan.FromMinutes(30));
                await _cacheService.SetAsync(emailCacheKey, userResponse, TimeSpan.FromMinutes(30));

                return userResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user with email: {Email}", request.Email);
                throw;
            }
        }

        /// <summary>
        /// Authenticates a user with email and password using cache optimization
        /// </summary>
        /// <param name="email">User's email</param>
        /// <param name="password">User's password</param>
        /// <returns>User information if authentication successful, null otherwise</returns>
        public async Task<UserResponse?> AuthenticateAsync(string email, string password)
        {
            try
            {
                _logger.LogInformation("Attempting authentication for email: {Email}", email);

                // Try cache first for user lookup
                var emailCacheKey = $"user:email:{email.ToLower()}";
                var cachedUser = await _cacheService.GetAsync<UserResponse>(emailCacheKey);

                UserEntity? user = null;

                if (cachedUser != null)
                {
                    // Get user from database for password verification (we don't cache passwords)
                    user = await _context.Users
                        .FirstOrDefaultAsync(u => u.Id == cachedUser.Id && u.IsActive);
                }
                else
                {
                    // Find user by email from database
                    user = await _context.Users
                        .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && u.IsActive);
                }

                if (user == null)
                {
                    _logger.LogWarning("Authentication failed - user not found: {Email}", email);
                    return null;
                }

                // Verify password
                var isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

                if (!isPasswordValid)
                {
                    _logger.LogWarning("Authentication failed - invalid password for: {Email}", email);
                    return null;
                }

                // Update last login time
                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Authentication successful for user ID: {UserId}", user.Id);

                // Create user response
                var userResponse = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    IsActive = user.IsActive,
                    Role = user.Role
                };

                // Update cache with latest data
                var userCacheKey = string.Format(CacheKeys.USER_PROFILE, user.Id);
                await _cacheService.SetAsync(userCacheKey, userResponse, TimeSpan.FromMinutes(30));
                await _cacheService.SetAsync(emailCacheKey, userResponse, TimeSpan.FromMinutes(30));

                // Cache user session for faster subsequent requests
                var sessionCacheKey = string.Format(CacheKeys.USER_SESSION, user.Id);
                await _cacheService.SetAsync(sessionCacheKey, userResponse, TimeSpan.FromMinutes(60));

                return userResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during authentication for email: {Email}", email);
                throw;
            }
        }

        /// <summary>
        /// Gets user information by ID with caching
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>User information</returns>
        public async Task<UserResponse?> GetUserByIdAsync(int userId)
        {
            try
            {
                // Check cache first
                var cacheKey = string.Format(CacheKeys.USER_PROFILE, userId);
                var cachedUser = await _cacheService.GetAsync<UserResponse>(cacheKey);

                if (cachedUser != null)
                {
                    _logger.LogDebug("User {UserId} retrieved from cache", userId);
                    return cachedUser;
                }

                // Get from database
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

                if (user == null)
                {
                    return null;
                }

                var userResponse = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    IsActive = user.IsActive,
                    Role = user.Role
                };

                // Cache the result
                await _cacheService.SetAsync(cacheKey, userResponse, TimeSpan.FromMinutes(30));

                return userResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by ID: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Gets user information by email with caching
        /// </summary>
        /// <param name="email">User's email</param>
        /// <returns>User information</returns>
        public async Task<UserResponse?> GetUserByEmailAsync(string email)
        {
            try
            {
                // Check cache first
                var emailCacheKey = $"user:email:{email.ToLower()}";
                var cachedUser = await _cacheService.GetAsync<UserResponse>(emailCacheKey);

                if (cachedUser != null)
                {
                    _logger.LogDebug("User with email {Email} retrieved from cache", email);
                    return cachedUser;
                }

                // Get from database
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && u.IsActive);

                if (user == null)
                {
                    return null;
                }

                var userResponse = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    IsActive = user.IsActive,
                    Role = user.Role
                };

                // Cache the result
                await _cacheService.SetAsync(emailCacheKey, userResponse, TimeSpan.FromMinutes(30));

                var userCacheKey = string.Format(CacheKeys.USER_PROFILE, user.Id);
                await _cacheService.SetAsync(userCacheKey, userResponse, TimeSpan.FromMinutes(30));

                return userResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email: {Email}", email);
                throw;
            }
        }

        /// <summary>
        /// Updates user information with cache invalidation
        /// </summary>
        /// <param name="userId">User ID to update</param>
        /// <param name="name">New name</param>
        /// <param name="email">New email</param>
        /// <returns>Updated user information</returns>
        public async Task<UserResponse?> UpdateUserAsync(int userId, string name, string email)
        {
            try
            {
                _logger.LogInformation("Updating user: {UserId}", userId);

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
                if (user == null)
                    return null;

                var oldEmail = user.Email;

                // Check if email is changing and if new email already exists
                if (user.Email.ToLower() != email.ToLower())
                {
                    var emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.Id != userId);
                    if (emailExists)
                        throw new InvalidOperationException("A user with this email already exists");
                    user.Email = email.ToLower();
                }

                user.Name = name;
                await _context.SaveChangesAsync();

                var userResponse = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    IsActive = user.IsActive,
                    Role = user.Role
                };

                // Invalidate and update cache
                var userCacheKey = string.Format(CacheKeys.USER_PROFILE, userId);
                var oldEmailCacheKey = $"user:email:{oldEmail}";
                var newEmailCacheKey = $"user:email:{email.ToLower()}";

                await _cacheService.RemoveAsync(userCacheKey);
                await _cacheService.RemoveAsync(oldEmailCacheKey);

                // Set new cache entries
                await _cacheService.SetAsync(userCacheKey, userResponse, TimeSpan.FromMinutes(30));
                await _cacheService.SetAsync(newEmailCacheKey, userResponse, TimeSpan.FromMinutes(30));

                _logger.LogInformation("Successfully updated user: {UserId}", userId);
                return userResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Changes user password with cache considerations
        /// </summary>
        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
                if (user == null)
                    return false;

                // Verify current password
                if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                    return false;

                // Set new password
                var salt = BCrypt.Net.BCrypt.GenerateSalt(12);
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, salt);
                user.PasswordSalt = salt;
                await _context.SaveChangesAsync();

                // Invalidate user session cache to force re-authentication
                var sessionCacheKey = string.Format(CacheKeys.USER_SESSION, userId);
                await _cacheService.RemoveAsync(sessionCacheKey);

                _logger.LogInformation("Password changed successfully for user: {UserId}", userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Checks if email is available with cache optimization
        /// </summary>
        public async Task<bool> IsEmailAvailableAsync(string email)
        {
            try
            {
                // Check cache first
                var emailCacheKey = $"user:email:{email.ToLower()}";
                var cachedUser = await _cacheService.GetAsync<UserResponse>(emailCacheKey);

                if (cachedUser != null)
                {
                    return false; // Email is taken
                }

                // Check database
                var exists = await _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.IsActive);
                return !exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking email availability: {Email}", email);
                throw;
            }
        }

        /// <summary>
        /// Deactivates a user with cache cleanup
        /// </summary>
        public async Task<bool> DeactivateUserAsync(int userId)
        {
            try
            {
                _logger.LogInformation("Deactivating user: {UserId}", userId);

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

                if (user == null)
                {
                    return false;
                }

                user.IsActive = false;
                await _context.SaveChangesAsync();

                // Clean up cache entries
                var userCacheKey = string.Format(CacheKeys.USER_PROFILE, userId);
                var emailCacheKey = $"user:email:{user.Email}";
                var sessionCacheKey = string.Format(CacheKeys.USER_SESSION, userId);

                await _cacheService.RemoveAsync(userCacheKey);
                await _cacheService.RemoveAsync(emailCacheKey);
                await _cacheService.RemoveAsync(sessionCacheKey);

                _logger.LogInformation("Successfully deactivated user: {UserId}", userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating user: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Updates last login time with cache update
        /// </summary>
        public async Task UpdateLastLoginAsync(int userId)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
                if (user != null)
                {
                    user.LastLoginAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();

                    // Update cached user data
                    var cacheKey = string.Format(CacheKeys.USER_PROFILE, userId);
                    var cachedUser = await _cacheService.GetAsync<UserResponse>(cacheKey);

                    if (cachedUser != null)
                    {
                        cachedUser.LastLoginAt = user.LastLoginAt;
                        await _cacheService.SetAsync(cacheKey, cachedUser, TimeSpan.FromMinutes(30));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating last login for user: {UserId}", userId);
                throw;
            }
        }
    }
}