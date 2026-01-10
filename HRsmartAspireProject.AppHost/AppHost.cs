using Aspire.Hosting;
using Microsoft.Extensions.Hosting;
using System.IO;

var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

// Python FastAPI microservice - HTTPS ONLY
// - Built from python-cv-service directory (Dockerfile in root)
// - HTTPS-only service (TLS enabled at application level)
// - Exposes HTTPS on port 8443 (NO HTTP port)
// - Health endpoint: GET /health (HTTPS only)
// - Uses self-signed certificates for local development
// IMPORTANT: The service name "cv-python-service" must match exactly for service discovery
// Note: Path is relative to AppHost project directory
// NOTE: If Docker is not available or the service fails to start, the app will still run
// but CV matching features will not work until the Python service is available
var cvPythonService = builder.AddDockerfile("cv-python-service", Path.GetFullPath(Path.Combine("..", "python-cv-service")))
    .WithHttpsEndpoint(targetPort: 8443, name: "https") // Explicitly name the endpoint for service discovery
    .WithHttpHealthCheck("/health"); // Aspire will use HTTPS automatically since only HTTPS endpoint is configured

var apiService = builder.AddProject<Projects.HRsmartAspireProject_ApiService>("apiservice")
    .WithHttpsEndpoint(7443, isProxied: false) 
    .WithHttpHealthCheck("/health")
    .WithEnvironment("CV_PYTHON_SERVICE_URL", cvPythonService.GetEndpoint("https")); // Pass endpoint URL via environment variable
    // Removed .WaitFor() - don't block startup if Python service fails to start

builder.AddProject<Projects.HRsmartAspireProject_Web>("webfrontend")
    .WithHttpsEndpoint(7444, isProxied: false)   
    .WithHttpHealthCheck("/health")
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();