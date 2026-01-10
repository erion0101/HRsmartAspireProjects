using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class CreateJobService : ICreateJobService
    {
        private readonly IApiService _apiService;

        public CreateJobService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<CompanyInfoDTO> GetCompanyInfoAsync()
        {
            return await _apiService.HttpGET<CompanyInfoDTO>("Auth/GetMyCompany");
        }

        public async Task<List<JobTypeItem>> GetJobTypesAsync()
        {
            return await _apiService.HttpGET<List<JobTypeItem>>("JobType/GetAll");
        }

        public async Task<List<DepartmentItem>> GetDepartmentsAsync()
        {
            return await _apiService.HttpGET<List<DepartmentItem>>("Departament/GetAll");
        }

        public async Task<Guid> CreateJobAsync(CreateJobRequest request)
        {
            return await _apiService.HttpPOST<Guid>("Jobs/Create", request);
        }
    }
}
