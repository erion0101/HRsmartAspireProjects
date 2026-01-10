using HRsmartAspireProject.Web.DATAdto;

namespace HRsmartAspireProject.Web.Services.IService
{
    public interface IProfileService
    {
        Task<UserProfileDTO?> GetProfileAsync();
        Task<List<UserApplicationDTO>> GetMyApplicationsAsync();
        Task<bool> UpdateProfileAsync(string? phoneNumber, string? linkedIn);
        Task<bool> DeleteApplicationAsync(Guid applicationId);
    }

    public class UserProfileDTO
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? LinkedIn { get; set; }
        public CVFileInfoDTO? CVFile { get; set; }
    }

    public class CVFileInfoDTO
    {
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }

    public class UserApplicationDTO
    {
        public Guid ApplicationId { get; set; }
        public Guid JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string EmploymentType { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public double? MatchScore { get; set; }
    }
}
