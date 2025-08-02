using Microsoft.EntityFrameworkCore;
using URLShortener.UserService.Data;
using URLShortener.UserService.Services;
using URLShortener.Shared.Interfaces;
using URLShortener.Shared.DTOs;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using Microsoft.Extensions.Caching.StackExchangeRedis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Database Configuration
builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Redis Configuration for Caching (Merit Level Requirement)
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
    options.InstanceName = "URLShortener.UserService";
});

// Redis Connection for advanced operations
builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
{
    var configuration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
    return ConnectionMultiplexer.Connect(configuration);
});

// Remove JWT and API Versioning for now - focus on Merit level caching
// You can add these later if needed

builder.Services.AddAuthorization();

// Dependency Injection - matching your existing interfaces and adding caching
builder.Services.AddScoped<URLShortener.Shared.Interfaces.IUserService, URLShortener.UserService.Services.UserService>();
builder.Services.AddScoped<ICacheService, CacheService>();

// Add other services as needed for your implementation

// HTTP Client for inter-service communication
builder.Services.AddHttpClient("UrlService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:UrlService:BaseUrl"]);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Swagger/OpenAPI - Simplified for now
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "URL Shortener User Service API",
        Version = "v1",
        Description = "User management service for URL Shortener application"
    });
});

// Health Checks - Simplified (Merit Level)
builder.Services.AddHealthChecks()
    .AddDbContextCheck<UserDbContext>();
// You can add Redis health check later: .AddRedis(connectionString)

// Logging
builder.Services.AddLogging(logging =>
{
    logging.ClearProviders();
    logging.AddConsole();
    logging.AddDebug();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Service API V1");
    });
}

// Middleware pipeline - Simplified
app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Remove authentication for now - focus on caching
// app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapHealthChecks("/health");

// Database migration and seeding (development only)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<UserDbContext>();
        try
        {
            context.Database.EnsureCreated();
            // Optional: Add seed data here
        }
        catch (Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while creating the database.");
        }
    }
}

app.Run();