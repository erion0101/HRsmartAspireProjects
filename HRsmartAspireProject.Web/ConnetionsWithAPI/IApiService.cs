using System.Net.Http;

namespace HRsmartAspireProject.Web.ConnetionsWithAPI
{
    public interface IApiService
    {
        Task<T> HttpGET<T>(string url);
        Task HttpDELETE(string url);
        Task<T> HttpPOST<T>(string url, object postData);
        Task<T> HttpPOSTMultipart<T>(string url, MultipartFormDataContent content);
        Task<T> HttpPUT<T>(string url, object putData);
        Task<(byte[] content, string? fileName, string? contentType)> DownloadFileAsync(string url);
    }
}
