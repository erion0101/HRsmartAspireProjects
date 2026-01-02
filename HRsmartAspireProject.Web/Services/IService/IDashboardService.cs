using HRsmartAspireProject.Web.DATAdto;

namespace HRsmartAspireProject.Web.Services.IService;

/// <summary>
/// Service interface for HR Dashboard
/// TODO: Replace with actual API service integration
/// </summary>
public interface IDashboardService
{
    Task<List<JobWithApplicantsDTO>> GetJobsWithApplicantsAsync();
    Task<JobWithApplicantsDTO?> GetJobWithApplicantsAsync(Guid jobId);
    Task<List<ApplicantDTO>> GetApplicantsForJobAsync(Guid jobId);
}

