using HRsmartAspireProject.ApiService.DTOs;

namespace HRsmartAspireProject.ApiService.Services;

/// <summary>
/// Service interface for communicating with the Python CV matching microservice.
/// Handles CV analysis, job matching, and scoring operations.
/// </summary>
public interface IPythonCvService
{
    /// <summary>
    /// Analyzes a candidate's CV against a job description and returns a match score.
    /// </summary>
    /// <param name="request">Job description and CV file data</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>CV-Job matching response with score, keywords, and summary</returns>
    Task<CvPythonMatchResponse> MatchCvWithJobAsync(CvPythonMatchRequest request, CancellationToken ct = default);

    /// <summary>
    /// Gets an example result from the Python service (for testing).
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Example CV-Job matching response</returns>
    Task<CvPythonMatchResponse> GetExampleResultAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets service information from the Python service.
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Service information as a dictionary</returns>
    Task<Dictionary<string, object>> GetServiceInfoAsync(CancellationToken ct = default);

    /// <summary>
    /// Checks the health status of the Python service.
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>True if the service is healthy, false otherwise</returns>
    Task<bool> CheckHealthAsync(CancellationToken ct = default);
}

