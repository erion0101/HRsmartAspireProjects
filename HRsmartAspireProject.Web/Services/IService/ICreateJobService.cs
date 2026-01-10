using HRsmartAspireProject.Web.DATAdto;

namespace HRsmartAspireProject.Web.Services.IService
{
    public interface ICreateJobService
    {
        Task<CompanyInfoDTO> GetCompanyInfoAsync();
        Task<List<JobTypeItem>> GetJobTypesAsync();
        Task<List<DepartmentItem>> GetDepartmentsAsync();
        Task<Guid> CreateJobAsync(CreateJobRequest request);
    }
}
