using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace URLShortener.Shared.DTOs
{
    /// <summary>
    /// Standard API response wrapper for all service responses
    /// </summary>
    /// <typeparam name="T">Type of data being returned</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indicates if the operation was successful
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// The actual data being returned (null if operation failed)
        /// </summary>
        public T? Data { get; set; }
        /// <summary>
        /// Error message if operation failed
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// List of validation errors (if applicable)
        /// </summary>
        public List<string>? Errors { get; set; }
        /// <summary>
        /// HTTP status code
        /// </summary>
        public int StatusCode { get; set; }
        /// <summary>
        /// Creates a successful response with data
        /// </summary>
        public static ApiResponse<T> SuccessResponse(T data, int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                StatusCode = statusCode
            };
        }
        /// <summary>
        /// Creates an error response with message
        /// </summary>
        public static ApiResponse<T> ErrorResponse(string errorMessage, int statusCode = 400)
        {
            return new ApiResponse<T>
            {
                Success = false,
                ErrorMessage = errorMessage,
                StatusCode = statusCode
            };
        }

        /// <summary>
        /// Creates an error response with validation errors
        /// </summary>
        public static ApiResponse<T> ValidationErrorResponse(List<string> errors, int statusCode = 400)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Errors = errors,
                StatusCode = statusCode
            };
        }
    }
}
