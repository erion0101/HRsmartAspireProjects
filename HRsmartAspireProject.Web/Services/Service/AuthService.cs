using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class AuthService : IAuthService
    {
        private readonly IApiService _apiService;
        private string _accessToken;

        public AuthService(IApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<AuthResult> RegisterAsync(string email, string password, string Firstname, string lastname)
        {
            var result = await _apiService.HttpPOST<AuthResult>("Auth/Register", new { Email = email, Password = password, FirstName = Firstname, LastName = lastname });
            return result;
        }
        public string GetAccessToken() => _accessToken;

        public async Task<AuthResult> LoginAsync(string email, string password)
        {
            var result = await _apiService.HttpPOST<AuthResult>("Auth/Login", new { Email = email, Password = password });

            // Ruaj access token në memory për sesionin aktual
            _accessToken = result.AccessToken;

            return result;
        }

        public async Task<TokenDTO> RefreshTokenAsync()
        {
            try
            {
                var token = await _apiService.HttpPOST<TokenDTO>("Auth/RefreshToken", new { });
                return token;
            }
            catch
            {
                _accessToken = null;
                return null;
            }
        }
        public async Task LogoutAsync()
        {
            try
            {
                await _apiService.HttpPOST<object>("Auth/Logout", new { });
            }
            catch
            {
                // Ignore errors
            }

            _accessToken = null;
        }

        public async Task<UserInfoDTO> GetUserInfoAsync()
        {
            try
            {
                return await _apiService.HttpGET<UserInfoDTO>("Auth/Me");
            }
            catch
            {
                return null;
            }
        }
    }
}
