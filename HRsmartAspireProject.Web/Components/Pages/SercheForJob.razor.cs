using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using Microsoft.AspNetCore.Components;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class SercheForJob : ComponentBase
    {
        [Inject]
        private NavigationManager NavigationManager { get; set; }
        [Inject]
        private IJobService JobService { get; set; }
        public List<GetJobListDTO> GetJobListDTOs { get; set; } = new();


        protected override async Task OnInitializedAsync()
        {
             GetJobListDTOs = await JobService.GetAllJobs();
            // return base.OnInitializedAsync();
        }
        private void GoToJob(Guid jobId)
        {
            NavigationManager.NavigateTo($"/job-description/{jobId}");
        }
    }
     
}
