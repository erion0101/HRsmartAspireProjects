using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;

namespace HRsmartAspireProject.Web.Services.Service;

/// <summary>
/// Dashboard Service that fetches real data from API
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly IApiService _apiService;

    public DashboardService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<JobWithApplicantsDTO>> GetJobsWithApplicantsAsync()
    {
        try
        {
            // Deserialize directly to our DTOs - the JSON structure from API matches our DTOs
            var result = await _apiService.HttpGET<List<JobWithApplicantsDTO>>("Jobs/GetJobsWithApplicants");
            return result ?? new List<JobWithApplicantsDTO>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching jobs with applicants: {ex.Message}");
            return new List<JobWithApplicantsDTO>();
        }
    }

    public async Task<JobWithApplicantsDTO?> GetJobWithApplicantsAsync(Guid jobId)
    {
        try
        {
            var allJobs = await GetJobsWithApplicantsAsync();
            return allJobs.FirstOrDefault(j => j.Id == jobId);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching job with applicants: {ex.Message}");
            return null;
        }
    }

    public async Task<List<ApplicantDTO>> GetApplicantsForJobAsync(Guid jobId)
    {
        try
        {
            var job = await GetJobWithApplicantsAsync(jobId);
            return job?.Applicants ?? new List<ApplicantDTO>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching applicants for job: {ex.Message}");
            return new List<ApplicantDTO>();
        }
    }
}

