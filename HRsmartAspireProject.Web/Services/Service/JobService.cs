using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class JobService : IJobService
    {
        private readonly IApiService _apiService;

        public JobService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<GetJobListDTO>> GetAllJobs()
        {
            try
            {
               return await _apiService.HttpGET<List<GetJobListDTO>>("Jobs/GetAllJobs");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<GetJobDTO> GetJobById(Guid id) =>
            await _apiService.HttpGET<GetJobDTO>($"Jobs/GetJobById?id={id}");
    }
}
