using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class Profile : ComponentBase
    {
        // Mock user data - UI only
        private MockUserInfo userInfo = new()
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com"
        };

        private string? phoneNumber = "+1 (555) 123-4567";
        private string? profileLink = "https://linkedin.com/in/johndoe";
        private string activeSection = "profile";
        private string? cvFileName = "John_Doe_Resume.pdf";
        private string? cvFileType = "PDF";
        private IBrowserFile? selectedFile;
        private bool isUploading = false;
        private bool isDragging = false;
        private string uploadMessage = string.Empty;
        private List<AppliedJobViewModel> appliedJobs = new();
        private CvUploadModel cvUploadModel = new();
        private InputFile? fileInputRef;

        protected override void OnInitialized()
        {
            // Load mock data
            LoadMockData();
        }

        private void LoadMockData()
        {
            // Mock applied jobs data
            appliedJobs = new List<AppliedJobViewModel>
            {
                new AppliedJobViewModel
                {
                    ApplicationId = Guid.NewGuid(),
                    JobId = Guid.NewGuid(),
                    JobTitle = "Senior Software Engineer",
                    CompanyName = "Tech Solutions Inc.",
                    Location = "San Francisco, CA",
                    JobType = "Full-time",
                    AppliedAt = DateTime.Now.AddDays(-5),
                    Deadline = DateTime.Now.AddDays(25),
                    OverallScore = 87.5
                },
                new AppliedJobViewModel
                {
                    ApplicationId = Guid.NewGuid(),
                    JobId = Guid.NewGuid(),
                    JobTitle = "Full Stack Developer",
                    CompanyName = "Innovation Labs",
                    Location = "Remote",
                    JobType = "Full-time",
                    AppliedAt = DateTime.Now.AddDays(-12),
                    Deadline = DateTime.Now.AddDays(18),
                    OverallScore = 92.3
                },
                new AppliedJobViewModel
                {
                    ApplicationId = Guid.NewGuid(),
                    JobId = Guid.NewGuid(),
                    JobTitle = "Backend Developer",
                    CompanyName = "Cloud Systems",
                    Location = "New York, NY",
                    JobType = "Part-time",
                    AppliedAt = DateTime.Now.AddDays(-20),
                    Deadline = DateTime.Now.AddDays(10),
                    OverallScore = 78.9
                }
            };
        }

        private void SetActiveSection(string section)
        {
            activeSection = section;
            uploadMessage = string.Empty;
        }

        private string GetInitials()
        {
            var first = userInfo.FirstName?.FirstOrDefault().ToString() ?? "";
            var last = userInfo.LastName?.FirstOrDefault().ToString() ?? "";
            return (first + last).ToUpper();
        }

        private async Task SaveProfile()
        {
            // UI only - simulate save
            uploadMessage = "Profile updated successfully!";
            await Task.Delay(2000);
            uploadMessage = string.Empty;
        }

        private void HandleFileSelected(InputFileChangeEventArgs e)
        {
            selectedFile = e.File;
            uploadMessage = string.Empty;
        }

        private void ClearSelectedFile()
        {
            selectedFile = null;
        }

        private void HandleDragEnter()
        {
            isDragging = true;
        }

        private void HandleDragLeave()
        {
            isDragging = false;
        }

        private void HandleDragOver()
        {
            isDragging = true;
        }

        private async Task HandleDrop(DragEventArgs e)
        {
            isDragging = false;
            // Note: File drop handling in Blazor requires JavaScript interop
            // For now, users can click to select files
        }

        private async Task HandleCvUpload()
        {
            if (selectedFile == null)
            {
                uploadMessage = "Please select a file to upload";
                return;
            }

            isUploading = true;
            uploadMessage = string.Empty;

            // UI only - simulate upload
            await Task.Delay(1500); // Simulate upload delay

            cvFileName = selectedFile.Name;
            cvFileType = Path.GetExtension(selectedFile.Name).ToUpper().Replace(".", "");
            selectedFile = null;
            uploadMessage = "CV uploaded successfully!";
            isUploading = false;
        }

        private void DeleteApplication(Guid applicationId)
        {
            // UI only - remove from list
            appliedJobs = appliedJobs.Where(j => j.ApplicationId != applicationId).ToList();
            uploadMessage = "Application removed successfully";
            StateHasChanged();
        }

        private class CvUploadModel { }

        private class AppliedJobViewModel
        {
            public Guid ApplicationId { get; set; }
            public Guid JobId { get; set; }
            public string JobTitle { get; set; } = string.Empty;
            public string CompanyName { get; set; } = string.Empty;
            public string Location { get; set; } = string.Empty;
            public string JobType { get; set; } = string.Empty;
            public DateTime AppliedAt { get; set; }
            public DateTime? Deadline { get; set; }
            public double? OverallScore { get; set; }
        }

        private class MockUserInfo
        {
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }
    }
}

