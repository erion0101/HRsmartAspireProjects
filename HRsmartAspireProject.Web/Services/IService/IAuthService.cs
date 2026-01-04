using HRsmartAspireProject.Web.DATAdto;

namespace HRsmartAspireProject.Web.Services.IService
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(string email, string password);
        Task<AuthResult> LoginCompanyAsync(string email, string password);
        Task<AuthResult> RegisterAsync(string email, string password,string Firstname,string lastname);
        Task<TokenDTO> RefreshTokenAsync();
        Task<UserInfoDTO> GetUserInfoAsync();
        Task<AuthResult> LogoutAsync();
        string GetAccessToken();
    }
}
