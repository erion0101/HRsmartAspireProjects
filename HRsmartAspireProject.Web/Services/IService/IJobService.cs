using HRsmartAspireProject.Web.DATAdto;

namespace HRsmartAspireProject.Web.Services.IService
{
    public interface IJobService
    {
        Task<List<GetJobListDTO>> GetAllJobs();
        Task<GetJobDTO> GetJobById(Guid jobId);
    }
}
