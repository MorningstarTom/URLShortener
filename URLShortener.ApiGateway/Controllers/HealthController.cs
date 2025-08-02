using Microsoft.AspNetCore.Mvc;

namespace URLShortener.ApiGateway.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly ILogger<HealthController> _logger;
        private readonly IConfiguration _configuration;

        public HealthController(ILogger<HealthController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetHealth()
        {
            return Ok(new
            {
                Status = "Healthy",
                Service = "API Gateway",
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0",
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"
            });
        }

        [HttpGet("services")]
        public async Task<IActionResult> CheckDownstreamServices()
        {
            var httpClient = new HttpClient();
            var services = new List<object>();

            // Check User Service
            try
            {
                var userServiceResponse = await httpClient.GetAsync("https://localhost:7001/api/health");
                services.Add(new
                {
                    Name = "UserService",
                    Status = userServiceResponse.IsSuccessStatusCode ? "Healthy" : "Unhealthy",
                    Url = "https://localhost:7001",
                    ResponseTime = userServiceResponse.Headers.Date?.ToString() ?? "N/A"
                });
            }
            catch (Exception ex)
            {
                services.Add(new
                {
                    Name = "UserService",
                    Status = "Unhealthy",
                    Url = "https://localhost:7001",
                    Error = ex.Message
                });
            }

            // Check URL Service (when you create it)
            try
            {
                var urlServiceResponse = await httpClient.GetAsync("https://localhost:7002/api/health");
                services.Add(new
                {
                    Name = "UrlService",
                    Status = urlServiceResponse.IsSuccessStatusCode ? "Healthy" : "Unhealthy",
                    Url = "https://localhost:7002",
                    ResponseTime = urlServiceResponse.Headers.Date?.ToString() ?? "N/A"
                });
            }
            catch (Exception ex)
            {
                services.Add(new
                {
                    Name = "UrlService",
                    Status = "Unhealthy",
                    Url = "https://localhost:7002",
                    Error = ex.Message
                });
            }

            return Ok(new
            {
                Gateway = "Healthy",
                Timestamp = DateTime.UtcNow,
                DownstreamServices = services
            });
        }
    }
}