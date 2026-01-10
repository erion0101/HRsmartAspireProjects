using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.Services.IService;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class CvService : ICvService
    {
        private readonly IApiService _apiService;

        public CvService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<bool> UploadCvAsync(IBrowserFile file)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                
                // Read file into byte array
                using var memoryStream = new MemoryStream();
                await file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024).CopyToAsync(memoryStream);
                var fileBytes = memoryStream.ToArray();
                
                // Create file content
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
                
                // Add file to form data
                content.Add(fileContent, "CvFile", file.Name);
                
                // Add other required fields (these will be set by the backend from claims)
                var fileExtension = Path.GetExtension(file.Name);
                content.Add(new StringContent(file.Name), "FileName");
                content.Add(new StringContent(fileExtension), "FileType");
                content.Add(new StringContent(Guid.Empty.ToString()), "UserID"); // Will be overridden by backend
                content.Add(new StringContent(DateTime.UtcNow.ToString("O")), "UploadedAt");
                
                // Make the request
                var result = await _apiService.HttpPOSTMultipart<object>("Cv/upload", content);
                return result != null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading CV: {ex.Message}");
                return false;
            }
        }
    }
}
