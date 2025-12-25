using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class ApplicationService : IApplicationService
    {
        private readonly IApiService _apiService;
        public ApplicationService(IApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task ApplyForJob(JobApplicationDTO jobApplication)=>
             await _apiService.HttpPOST<JobApplicationDTO>("Applications/Applys", jobApplication);

        public async Task<bool> HasUserApplied(Guid jobId, Guid userId)=>
            await _apiService.HttpGET<bool>($"Applications/HasUserApplied?UserId={userId}&JobId={jobId}");
    }
}
