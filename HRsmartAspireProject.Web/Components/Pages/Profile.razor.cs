using HRsmartAspireProject.Web.Services.IService;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class Profile : ComponentBase
    {
        [Inject] private IProfileService ProfileService { get; set; } = default!;
        [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;
        [Inject] private ICvService CvService { get; set; } = default!;

        private UserProfileDTO? userProfile;
        private MockUserInfo userInfo = new();
        private string? phoneNumber;
        private string? originalPhoneNumber;
        private string? profileLink;
        private string? originalProfileLink;
        private string activeSection = "profile";
        private string? cvFileName;
        private string? cvFileType;
        private IBrowserFile? selectedFile;
        private bool isUploading = false;
        private bool isDragging = false;
        private bool isLoading = true;
        private bool isSaving = false;
        private bool hasUnsavedChanges = false;
        private string uploadMessage = string.Empty;
        private List<AppliedJobViewModel> appliedJobs = new();
        private CvUploadModel cvUploadModel = new();
        private InputFile? fileInputRef;

        protected override async Task OnInitializedAsync()
        {
            await LoadProfileData();
        }

        private async Task LoadProfileData()
        {
            try
            {
                isLoading = true;
                
                // Load user profile
                userProfile = await ProfileService.GetProfileAsync();
                if (userProfile != null)
                {
                    userInfo = new MockUserInfo
                    {
                        FirstName = userProfile.FirstName,
                        LastName = userProfile.LastName,
                        Email = userProfile.Email
                    };
                    phoneNumber = userProfile.PhoneNumber;
                    originalPhoneNumber = userProfile.PhoneNumber;
                    profileLink = userProfile.LinkedIn;
                    originalProfileLink = userProfile.LinkedIn;
                    
                    // Load CV file info if exists
                    if (userProfile.CVFile != null)
                    {
                        cvFileName = userProfile.CVFile.FileName;
                        cvFileType = userProfile.CVFile.FileType;
                    }
                }
                
                // Reset unsaved changes flag after loading
                hasUnsavedChanges = false;

                // Load applied jobs
                var applications = await ProfileService.GetMyApplicationsAsync();
                appliedJobs = applications.Select(app => new AppliedJobViewModel
                {
                    ApplicationId = app.ApplicationId,
                    JobId = app.JobId,
                    JobTitle = app.JobTitle,
                    CompanyName = app.CompanyName,
                    Location = app.Location,
                    JobType = app.EmploymentType,
                    AppliedAt = app.AppliedAt,
                    OverallScore = app.MatchScore
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading profile data: {ex.Message}");
                uploadMessage = $"Error loading profile: {ex.Message}";
            }
            finally
            {
                isLoading = false;
            }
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

        private void OnFieldChanged()
        {
            // Check if there are unsaved changes
            hasUnsavedChanges = (phoneNumber != originalPhoneNumber) || (profileLink != originalProfileLink);
            StateHasChanged();
        }

        private async Task SaveProfile()
        {
            try
            {
                isSaving = true;
                uploadMessage = string.Empty;
                
                // Call API to save profile changes
                var success = await ProfileService.UpdateProfileAsync(phoneNumber, profileLink);
                
                if (success)
                {
                    // Update the original values after successful save
                    originalPhoneNumber = phoneNumber;
                    originalProfileLink = profileLink;
                    
                    hasUnsavedChanges = false;
                    uploadMessage = "Profile updated successfully!";
                    
                    // Reload profile data to ensure consistency
                    await LoadProfileData();
                }
                else
                {
                    uploadMessage = "Failed to update profile. Please try again.";
                }
                
                await Task.Delay(1500);
                uploadMessage = string.Empty;
            }
            catch (Exception ex)
            {
                uploadMessage = $"Error saving profile: {ex.Message}";
            }
            finally
            {
                isSaving = false;
            }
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

            try
            {
                // Upload CV to database
                var success = await CvService.UploadCvAsync(selectedFile);
                
                if (success)
                {
                    cvFileName = selectedFile.Name;
                    cvFileType = Path.GetExtension(selectedFile.Name).ToUpper().Replace(".", "");
                    selectedFile = null;
                    uploadMessage = "CV uploaded successfully!";
                    
                    // Reload profile data to get updated CV info
                    await LoadProfileData();
                }
                else
                {
                    uploadMessage = "Failed to upload CV. Please try again.";
                }
            }
            catch (Exception ex)
            {
                uploadMessage = $"Error uploading CV: {ex.Message}";
            }
            finally
            {
                isUploading = false;
            }
        }

        private async Task DeleteApplication(Guid applicationId)
        {
            try
            {
                uploadMessage = string.Empty;
                StateHasChanged();
                
                // Delete from database
                var success = await ProfileService.DeleteApplicationAsync(applicationId);
                
                if (success)
                {
                    // Remove from UI list
                    appliedJobs = appliedJobs.Where(j => j.ApplicationId != applicationId).ToList();
                    uploadMessage = "Application removed successfully";
                    
                    // Reload profile data to ensure consistency
                    await LoadProfileData();
                }
                else
                {
                    uploadMessage = "Failed to delete application. Please try again.";
                }
                
                await Task.Delay(2000);
                uploadMessage = string.Empty;
                await InvokeAsync(StateHasChanged);
            }
            catch (System.Net.Http.HttpRequestException httpEx)
            {
                uploadMessage = $"Error: {httpEx.Message}";
                Console.WriteLine($"[Profile] HTTP Error deleting application: {httpEx.Message}");
                await Task.Delay(2000);
                uploadMessage = string.Empty;
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                uploadMessage = $"Error deleting application: {ex.Message}";
                Console.WriteLine($"[Profile] Error deleting application: {ex.Message}");
                Console.WriteLine($"[Profile] StackTrace: {ex.StackTrace}");
                await Task.Delay(2000);
                uploadMessage = string.Empty;
                await InvokeAsync(StateHasChanged);
            }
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

