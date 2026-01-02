using Application.DTOs;
using Application.Extension;
using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Application.Services.IServices;
using Application.Services.Service;
using AspNetCoreRateLimit;
using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObject;
using FluentValidation;
using HRsmartAspireProject.ApiService.Services;
using HRsmartAspireProject.Domain.Interfaces;
using Infrastruction.dbContext;
using Infrastruction.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// Add service defaults but we'll configure Python service client separately
builder.AddServiceDefaults();

var configuration = builder.Configuration;

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddMemoryCache();

builder.Services.Configure<IpRateLimitOptions>(options =>
{
    options.EnableEndpointRateLimiting = true;
    options.StackBlockedRequests = false;
    options.HttpStatusCode = 429; // Too Many Requests
    options.RealIpHeader = "X-Real-IP";
    options.ClientIdHeader = "X-ClientId";
    options.GeneralRules = new List<RateLimitRule>
    {
        new RateLimitRule
        {
            Endpoint = "*:/refresh-token",
            Period = "1m",
            Limit = 5 // Max 5 requests per minute
        }
    };
});

builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

builder.Services.AddInMemoryRateLimiting();




builder.Services.AddSwaggerGen(options =>
{
     options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "HRsmart Aspire API",
        Version = "v1",
        Description = "API for HRsmart Aspire Project with CV Job Matching. " +
                     "Note: File upload endpoint (/api/cv-job/match/upload) is available but excluded from Swagger UI. " +
                     "Use Postman or curl to test file uploads."
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    throw new Exception("DefaultConnection is missing in appsettings.json");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<ICVFileRepository, CVFileRepository>();
builder.Services.AddScoped<IRecommendedJobRepository, RecommendedJobRepository>();
builder.Services.AddScoped<IJobAiResultRepository, JobAiResultRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IDepartamentReposiotry, DepartamentRepository>();
builder.Services.AddScoped<LoginAttemptService>();
builder.Services.AddScoped<IJobTypeRepository, JobTypeRepository>();

builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();

builder.Services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
builder.Services.Configure<OpenAIOptions>(configuration.GetSection("OpenAI"));

builder.Services.AddHttpClient<IAIService, OpenAIAIService>();

// Python CV Service - HTTPS ONLY Configuration
// Aspire service discovery will resolve "cv-python-service" to the container HTTPS endpoint (port 8443)
// This service ONLY uses HTTPS - no HTTP fallback is allowed
// WARNING: This configuration accepts self-signed certificates for DEVELOPMENT ONLY.
// In production, use proper CA-signed certificates and remove the custom validation callback.
// Note: Service discovery is enabled globally via AddServiceDefaults(), and we use https+http:// format
// in the URIs to enable service discovery resolution. Since only HTTPS endpoint exists, it will use HTTPS.
// Fallback: If CV_PYTHON_SERVICE_URL environment variable is set, use it directly (from AppHost endpoint reference)
// IMPORTANT: Extended timeout (5 minutes) for first request when models are downloading
builder.Services.AddHttpClient("cv-python-service", (serviceProvider, client) =>
{
    // Try to get the endpoint URL from environment variable (set by AppHost)
    var endpointUrl = builder.Configuration["CV_PYTHON_SERVICE_URL"];
    if (!string.IsNullOrEmpty(endpointUrl))
    {
        // Use the endpoint URL directly from AppHost configuration
        client.BaseAddress = new Uri(endpointUrl);
    }
    // Otherwise, let service discovery handle it via https+http://cv-python-service format
    
    // Set extended timeout for Python service (first request may download models ~30-60s)
    client.Timeout = TimeSpan.FromMinutes(5);
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();
    
    // ⚠️ DEVELOPMENT ONLY: Accept self-signed certificates
    // This bypasses certificate validation for local development.
    // DO NOT use this in production!
    // In production, ensure proper CA-signed certificates are used.
    if (builder.Environment.IsDevelopment())
    {
        handler.ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
    }
    // In production, default certificate validation will be used (no custom callback)
    
    return handler;
});
// Configure resilience handler with extended timeout using named options
// The default handler from AddServiceDefaults() has a 30s timeout which is too short
// Using named options pattern to configure this specific client
builder.Services.Configure<HttpStandardResilienceOptions>("cv-python-service", options =>
{
    // Override the default 30s timeout with 5 minutes for Python service
    // This allows time for models to download on first request (30-60s)
    options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(5);
    options.Retry.MaxRetryAttempts = 2; // Reduce retries since timeout is longer
});

// Register Python CV service for communicating with the Python microservice
builder.Services.AddScoped<IPythonCvService, PythonCvService>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(RegisterCommand).Assembly);
});

builder.Services.AddValidatorsFromAssemblyContaining<RegisterCommand>();
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is not configured"))
        )
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.ContainsKey("access_token"))
            {
                context.Token = context.Request.Cookies["access_token"];
            }
            return Task.CompletedTask;
        }
    };
});


var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS & Auth
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseIpRateLimiting();


// Map endpoints
app.MapControllers();



app.Run();