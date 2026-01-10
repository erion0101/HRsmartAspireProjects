using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class ApplicationService : IApplicationService
    {
        private readonly IApiService _apiService;
        public ApplicationService(IApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task ApplyForJob(JobApplicationDTO jobApplication)
        {
            try
            {
                await _apiService.HttpPOST<JobApplicationDTO>("Applications/Applys", jobApplication);
            }
            catch (System.Net.Http.HttpRequestException ex)
            {
                // Try to extract error message from JSON response
                try
                {
                    // The error message format from API is: "Kërkesa dështoi me statusin {StatusCode}. Përgjigja e API-së: {errorMessage}"
                    // Extract the JSON part after "Përgjigja e API-së: "
                    var errorJsonStart = ex.Message.IndexOf("Përgjigja e API-së: ");
                    if (errorJsonStart >= 0)
                    {
                        var jsonPart = ex.Message.Substring(errorJsonStart + "Përgjigja e API-së: ".Length);
                        var errorResponse = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(jsonPart);
                        
                        if (errorResponse.TryGetProperty("Message", out var messageElement))
                        {
                            var message = messageElement.GetString();
                            if (!string.IsNullOrEmpty(message))
                            {
                                throw new InvalidOperationException(message);
                            }
                        }
                    }
                }
                catch (System.Text.Json.JsonException)
                {
                    // If JSON parsing fails, fall back to checking message content
                }
                
                // Fallback: Check if message contains CV-related keywords
                if (ex.Message.Contains("CV") || ex.Message.Contains("ngarkuar") || ex.Message.Contains("CV-në"))
                {
                    throw new InvalidOperationException("Ju duhet të keni ngarkuar një CV për të aplikuar për këtë punë. Ju lutem shkoni te profili juaj dhe ngarkoni CV-në tuaj.");
                }
                
                throw;
            }
        }

        public async Task<bool> HasUserApplied(Guid jobId, Guid userId)=>
            await _apiService.HttpGET<bool>($"Applications/HasUserApplied?UserId={userId}&JobId={jobId}");
    }
}
