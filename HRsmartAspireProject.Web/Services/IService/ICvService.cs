using Microsoft.AspNetCore.Components.Forms;

namespace HRsmartAspireProject.Web.Services.IService
{
    public interface ICvService
    {
        Task<bool> UploadCvAsync(IBrowserFile file);
    }
}
