using HRsmartAspireProject.Web.DATAdto;

namespace HRsmartAspireProject.Web.Services.IService
{
    public interface IApplicationService
    {
        Task ApplyForJob(JobApplicationDTO jobApplication);
        Task<bool> HasUserApplied(Guid jobId, Guid userId);

    }
}
