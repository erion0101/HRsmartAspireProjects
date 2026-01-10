using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class CreateJob : ComponentBase
    {
        [Inject] private ICreateJobService CreateJobService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private CreateJobModel jobModel = new();
        private bool isSubmitting = false;
        private string message = string.Empty;
        private List<ErrorMessage> errorMessages = new();
        private List<JobTypeItem> jobTypes = new();
        private List<DepartmentItem> departments = new();
        private bool isLoadingData = true;
        private string selectedDepartmentId = string.Empty;
        private string selectedJobTypeId = string.Empty;
        private string companyName = string.Empty;
        private Guid companyId = Guid.Empty;

        private class ErrorMessage
        {
            public Guid Id { get; set; } = Guid.NewGuid();
            public string Text { get; set; } = string.Empty;
        }

        protected override async Task OnInitializedAsync()
        {
            await LoadCompanyInfo();
            await LoadDropdownData();
        }

        private async Task LoadCompanyInfo()
        {
            try
            {
                var companyInfo = await CreateJobService.GetCompanyInfoAsync();
                if (companyInfo != null)
                {
                    companyName = companyInfo.CompanyName;
                    companyId = companyInfo.Id;
                }
            }
            catch (Exception ex)
            {
                errorMessages.Add(new ErrorMessage { Text = $"Error loading company information: {ex.Message}" });
            }
        }

        private async Task LoadDropdownData()
        {
            try
            {
                isLoadingData = true;
                var jobTypesResult = await CreateJobService.GetJobTypesAsync();
                var departmentsResult = await CreateJobService.GetDepartmentsAsync();

                if (jobTypesResult != null)
                {
                    jobTypes = jobTypesResult;
                }
                if (departmentsResult != null)
                {
                    departments = departmentsResult;
                }
            }
            catch (Exception ex)
            {
                errorMessages.Add(new ErrorMessage { Text = $"Error loading dropdown data: {ex.Message}" });
            }
            finally
            {
                isLoadingData = false;
            }
        }

        private void CloseErrorMessage(Guid errorId)
        {
            errorMessages.RemoveAll(e => e.Id == errorId);
        }

        private void HandleInvalidSubmit(EditContext editContext)
        {
            var validationMessages = editContext.GetValidationMessages();
            errorMessages.Clear();
            
            foreach (var validationMessage in validationMessages)
            {
                errorMessages.Add(new ErrorMessage { Text = validationMessage });
            }
        }

        private async Task HandleCreateJob()
        {
            isSubmitting = true;
            message = string.Empty;

            try
            {
                var request = new CreateJobRequest
                {
                    Title = jobModel.Title,
                    Location = jobModel.Location,
                    EmploymentType = jobModel.EmploymentType,
                    MinSalary = jobModel.MinSalary,
                    MaxSalary = jobModel.MaxSalary,
                    PostedAt = DateTime.UtcNow,
                    IsActive = jobModel.IsActive,
                    CompanyID = companyId,
                    DepartamentId = Guid.Parse(selectedDepartmentId),
                    JobTypeId = Guid.Parse(selectedJobTypeId),
                    Description = new DescriptionRequest
                    {
                        RoleDescription = jobModel.Description.RoleDescription,
                        Requirements = jobModel.Description.Requirements,
                        Accountability = jobModel.Description.Accountability,
                        PreferredQualifications = jobModel.Description.PreferredQualifications,
                        Benefits = jobModel.Description.Benefits
                    }
                };

                if (companyId == Guid.Empty)
                {
                    errorMessages.Clear();
                    errorMessages.Add(new ErrorMessage { Text = "Company information not found. Please log in again." });
                    return;
                }

                if (string.IsNullOrEmpty(selectedDepartmentId) || string.IsNullOrEmpty(selectedJobTypeId))
                {
                    errorMessages.Clear();
                    errorMessages.Add(new ErrorMessage { Text = "Please select both Department and Job Type." });
                    return;
                }

                try
                {
                    var jobId = await CreateJobService.CreateJobAsync(request);
                    
                    errorMessages.Clear();
                    message = "Job created successfully! Redirecting to dashboard...";
                    await Task.Delay(2000);
                    Navigation.NavigateTo("/hr-dashboard");
                }
                catch (HttpRequestException httpEx)
                {
                    errorMessages.Clear();
                    errorMessages.Add(new ErrorMessage { Text = $"Job creation failed: {httpEx.Message}" });
                }
            }
            catch (Exception ex)
            {
                errorMessages.Clear();
                errorMessages.Add(new ErrorMessage { Text = $"There was a problem with the server. Please try later. Error: {ex.Message}" });
            }
            finally
            {
                isSubmitting = false;
            }
        }

        public class CreateJobModel
        {
            [Required(ErrorMessage = "Job Title is required.")]
            [StringLength(200, ErrorMessage = "Job Title cannot exceed 200 characters.")]
            public string Title { get; set; } = string.Empty;

            [Required(ErrorMessage = "Location is required.")]
            [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters.")]
            public string Location { get; set; } = string.Empty;

            [Required(ErrorMessage = "Employment Type is required.")]
            [StringLength(50, ErrorMessage = "Employment Type cannot exceed 50 characters.")]
            public string EmploymentType { get; set; } = string.Empty;

            [Range(0, double.MaxValue, ErrorMessage = "Min Salary must be a positive number.")]
            public decimal MinSalary { get; set; } = 0;

            [Range(0, double.MaxValue, ErrorMessage = "Max Salary must be a positive number.")]
            public decimal MaxSalary { get; set; } = 0;

            public bool IsActive { get; set; } = true;


            public JobDescriptionModel Description { get; set; } = new();
        }

        public class JobDescriptionModel
        {
            [StringLength(5000, ErrorMessage = "Role Description cannot exceed 5000 characters.")]
            public string RoleDescription { get; set; } = string.Empty;

            [StringLength(5000, ErrorMessage = "Requirements cannot exceed 5000 characters.")]
            public string Requirements { get; set; } = string.Empty;

            [StringLength(5000, ErrorMessage = "Accountability cannot exceed 5000 characters.")]
            public string Accountability { get; set; } = string.Empty;

            [StringLength(5000, ErrorMessage = "Preferred Qualifications cannot exceed 5000 characters.")]
            public string PreferredQualifications { get; set; } = string.Empty;

            [StringLength(5000, ErrorMessage = "Benefits cannot exceed 5000 characters.")]
            public string Benefits { get; set; } = string.Empty;
        }

    }
}
