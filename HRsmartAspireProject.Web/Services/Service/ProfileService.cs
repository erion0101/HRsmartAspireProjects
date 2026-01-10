using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.Services.IService;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class ProfileService : IProfileService
    {
        private readonly IApiService _apiService;

        public ProfileService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<UserProfileDTO?> GetProfileAsync()
        {
            try
            {
                return await _apiService.HttpGET<UserProfileDTO>("Auth/GetProfile");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching profile: {ex.Message}");
                return null;
            }
        }

        public async Task<List<UserApplicationDTO>> GetMyApplicationsAsync()
        {
            try
            {
                var result = await _apiService.HttpGET<List<UserApplicationDTO>>("Auth/GetMyApplications");
                return result ?? new List<UserApplicationDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching applications: {ex.Message}");
                return new List<UserApplicationDTO>();
            }
        }

        public async Task<bool> UpdateProfileAsync(string? phoneNumber, string? linkedIn)
        {
            try
            {
                var request = new { PhoneNumber = phoneNumber, LinkedIn = linkedIn };
                var result = await _apiService.HttpPUT<UpdateProfileResponse>("Auth/UpdateProfile", request);
                return result?.Success ?? false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating profile: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteApplicationAsync(Guid applicationId)
        {
            try
            {
                await _apiService.HttpDELETE($"Applications/{applicationId}");
                return true;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Error deleting application: {ex.Message}");
                throw; // Re-throw to let caller handle it
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting application: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        private class UpdateProfileResponse
        {
            public bool Success { get; set; }
            public string? Message { get; set; }
        }
    }
}
