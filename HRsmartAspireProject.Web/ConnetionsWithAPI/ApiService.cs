
using System.Net;
using System.Security.Claims;
using System.Text.Json;

namespace HRsmartAspireProject.Web.ConnetionsWithAPI
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7443/api/");
        }

        public async Task<T> HttpGET<T>(string url)
        {
            try
            {
                using var response = await _httpClient.GetAsync(url);
                Console.WriteLine($"RequestUri={response.RequestMessage.RequestUri} Status={response.StatusCode}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                else
                {
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Kërkesa dështoi me statusin {response.StatusCode}. Përgjigja e API-së: {errorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gabim në kërkesën HTTP GET: {ex.Message}");
                throw;
            }
        }

        public async Task<T> HttpPOST<T>(string url, object postData)
        {
            try
            {
                using var response = await _httpClient.PostAsJsonAsync(url, postData);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                else
                {
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Kërkesa dështoi me statusin {response.StatusCode}. Përgjigja e API-së: {errorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gabim në kërkesën HTTP POST: {ex.Message}");
                throw;
            }
        }

        public async Task HttpDELETE(string url)
        {
            try
            {
                using var response = await _httpClient.DeleteAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Kërkesa dështoi me statusin {response.StatusCode}. Përgjigja e API-së: {errorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gabim në kërkesën HTTP DELETE: {ex.Message}");
                throw;
            }
        }
    }

}
