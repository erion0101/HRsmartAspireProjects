using System.Net.Http.Json;
using HRsmartAspireProject.ApiService.DTOs;
using Microsoft.Extensions.Logging;

namespace HRsmartAspireProject.ApiService.Services;

/// <summary>
/// Service implementation for communicating with the Python CV matching microservice.
/// Uses Aspire service discovery to resolve the Python service endpoint.
/// </summary>
public class PythonCvService : IPythonCvService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PythonCvService> _logger;

    public PythonCvService(IHttpClientFactory httpClientFactory, ILogger<PythonCvService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("cv-python-service");
        _logger = logger;
    }

    /// <summary>
    /// Analyzes a candidate's CV against a job description and returns a match score.
    /// </summary>
    public async Task<CvPythonMatchResponse> MatchCvWithJobAsync(CvPythonMatchRequest request, CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Sending CV match request to Python service - Job: {JobTitle}, CV: {FileName} ({FileSize} bytes)",
                request.Title ?? "Unknown",
                request.Cv?.FileName ?? "Unknown",
                request.Cv?.CvFile?.Length ?? 0
            );

            // Use service discovery format - Aspire will resolve to https://cv-python-service:8443
            // If BaseAddress is set (from CV_PYTHON_SERVICE_URL env var), use relative URI
            // Otherwise, use full URI with service discovery format
            var requestUri = _httpClient.BaseAddress != null 
                ? "/api/cv-job/match"  // Use relative URI if BaseAddress is set
                : "https+http://cv-python-service/api/cv-job/match"; // Use service discovery format
            
            _logger.LogDebug("Calling Python service: {RequestUri} (BaseAddress: {BaseAddress})", 
                requestUri, _httpClient.BaseAddress?.ToString() ?? "null");
            
            var response = await _httpClient.PostAsJsonAsync(
                requestUri,
                request,
                cancellationToken: ct
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError(
                    "Python service returned error: {StatusCode} - {ErrorBody}",
                    response.StatusCode,
                    errorBody
                );
                throw new HttpRequestException(
                    $"Python service request failed with status {response.StatusCode}. Response: {errorBody}",
                    null,
                    response.StatusCode
                );
            }

            var result = await response.Content.ReadFromJsonAsync<CvPythonMatchResponse>(cancellationToken: ct);

            if (result is null)
            {
                _logger.LogError("Python service returned null response");
                throw new InvalidOperationException("Python service returned null response");
            }

            _logger.LogInformation(
                "CV match completed successfully - Score: {MatchScore}%",
                result.MatchScore
            );

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while calling Python CV matching service");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while calling Python CV matching service");
            throw;
        }
    }

    /// <summary>
    /// Gets an example result from the Python service (for testing).
    /// </summary>
    public async Task<CvPythonMatchResponse> GetExampleResultAsync(CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Requesting example result from Python service");

            // Use relative URI if BaseAddress is set, otherwise use service discovery format
            var requestUri = _httpClient.BaseAddress != null 
                ? "/api/cv-job/example-result"
                : "https+http://cv-python-service/api/cv-job/example-result";
            
            var response = await _httpClient.GetAsync(requestUri, ct);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError(
                    "Python service returned error: {StatusCode} - {ErrorBody}",
                    response.StatusCode,
                    errorBody
                );
                throw new HttpRequestException(
                    $"Python service request failed with status {response.StatusCode}. Response: {errorBody}",
                    null,
                    response.StatusCode
                );
            }

            var result = await response.Content.ReadFromJsonAsync<CvPythonMatchResponse>(cancellationToken: ct);

            if (result is null)
            {
                _logger.LogError("Python service returned null response");
                throw new InvalidOperationException("Python service returned null response");
            }

            _logger.LogInformation("Example result retrieved successfully - Score: {MatchScore}%", result.MatchScore);
            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while getting example result from Python service");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while getting example result from Python service");
            throw;
        }
    }

    /// <summary>
    /// Gets service information from the Python service.
    /// </summary>
    public async Task<Dictionary<string, object>> GetServiceInfoAsync(CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Requesting service info from Python service");

            // Use relative URI if BaseAddress is set, otherwise use service discovery format
            var requestUri = _httpClient.BaseAddress != null 
                ? "/api/cv-job/info"
                : "https+http://cv-python-service/api/cv-job/info";
            
            var response = await _httpClient.GetAsync(requestUri, ct);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError(
                    "Python service returned error: {StatusCode} - {ErrorBody}",
                    response.StatusCode,
                    errorBody
                );
                throw new HttpRequestException(
                    $"Python service request failed with status {response.StatusCode}. Response: {errorBody}",
                    null,
                    response.StatusCode
                );
            }

            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>(cancellationToken: ct);

            if (result is null)
            {
                _logger.LogError("Python service returned null response");
                throw new InvalidOperationException("Python service returned null response");
            }

            _logger.LogInformation("Service info retrieved successfully");
            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while getting service info from Python service");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while getting service info from Python service");
            throw;
        }
    }

    /// <summary>
    /// Checks the health status of the Python service.
    /// </summary>
    public async Task<bool> CheckHealthAsync(CancellationToken ct = default)
    {
        try
        {
            // Use relative URI if BaseAddress is set, otherwise use service discovery format
            var requestUri = _httpClient.BaseAddress != null 
                ? "/health"
                : "https+http://cv-python-service/health";
            
            var response = await _httpClient.GetAsync(requestUri, ct);

            var isHealthy = response.IsSuccessStatusCode;

            if (isHealthy)
            {
                _logger.LogInformation("Python service health check passed");
            }
            else
            {
                _logger.LogWarning(
                    "Python service health check failed with status: {StatusCode}",
                    response.StatusCode
                );
            }

            return isHealthy;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while checking Python service health");
            return false;
        }
    }
}

