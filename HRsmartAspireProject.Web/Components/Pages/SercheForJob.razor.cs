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
        public List<GetJobListDTO> filteredJobs { get; set; } = new();
        
        // Filter properties
        private string searchTerm = string.Empty;
        private string selectedCategory = string.Empty;
        private string selectedType = string.Empty;
        private string selectedLocation = string.Empty;
        
        // Available options for dropdowns
        public List<string> availableCategories { get; set; } = new();
        public List<string> availableTypes { get; set; } = new();
        public List<string> availableLocations { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            GetJobListDTOs = await JobService.GetAllJobs();
            
            // Populate available filter options from actual job data
            availableCategories = GetJobListDTOs
                .Select(j => j.DepartamentName)
                .Where(d => !string.IsNullOrWhiteSpace(d))
                .Distinct()
                .OrderBy(d => d)
                .ToList();
            
            availableTypes = GetJobListDTOs
                .Select(j => j.JobTypeName)
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct()
                .OrderBy(t => t)
                .ToList();
            
            availableLocations = GetJobListDTOs
                .Select(j => j.Location)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Distinct()
                .OrderBy(l => l)
                .ToList();
            
            // Initially show all jobs
            filteredJobs = GetJobListDTOs;
        }
        
        private void HandleSearch()
        {
            ApplyFilters();
        }
        
        private void ApplyFilters()
        {
            IEnumerable<GetJobListDTO> query = GetJobListDTOs.AsEnumerable();
            
            // Filter by search term (title or company name)
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(j => 
                    j.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    j.CompanyName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                );
            }
            
            // Filter by category (Department) - only if not "All"
            if (!string.IsNullOrWhiteSpace(selectedCategory))
            {
                query = query.Where(j => 
                    j.DepartamentName.Equals(selectedCategory, StringComparison.OrdinalIgnoreCase)
                );
            }
            
            // Filter by type (JobType) - only if not "All"
            if (!string.IsNullOrWhiteSpace(selectedType))
            {
                query = query.Where(j => 
                    j.JobTypeName.Equals(selectedType, StringComparison.OrdinalIgnoreCase)
                );
            }
            
            // Filter by location - only if not "All"
            if (!string.IsNullOrWhiteSpace(selectedLocation))
            {
                query = query.Where(j => 
                    j.Location.Equals(selectedLocation, StringComparison.OrdinalIgnoreCase)
                );
            }
            
            filteredJobs = query.ToList();
            StateHasChanged();
        }
        
        private void GoToJob(Guid jobId)
        {
            NavigationManager.NavigateTo($"/job-description/{jobId}");
        }
    }
     
}
