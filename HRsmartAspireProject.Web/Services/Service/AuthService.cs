using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.DependencyInjection;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class AuthService : IAuthService
    {
        private readonly IApiService _apiService;
        private readonly IServiceProvider _serviceProvider;
        private readonly TokenStorageService _tokenStorage;

        private Timer? _refreshTimer;

        public AuthService(IApiService apiService, IServiceProvider serviceProvider, TokenStorageService tokenStorage)
        {
            _apiService = apiService;
            _serviceProvider = serviceProvider;
            _tokenStorage = tokenStorage;
        }

        private JwtAuthenticationStateProvider GetAuthStateProvider()
        {
            return _serviceProvider.GetRequiredService<JwtAuthenticationStateProvider>();
        }
        public async Task<AuthResult> RegisterAsync(string Firstname, string lastname, string email, string password)
        {
            var result = await _apiService.HttpPOST<AuthResult>("Auth/Register", new { FirstName = Firstname, LastName = lastname, Email = email, Password = password });
            
            // Store token if registration was successful
            if (result != null && result.Success && !string.IsNullOrEmpty(result.AccessToken))
            {
                _tokenStorage.SetAccessToken(result.AccessToken);
                GetAuthStateProvider().NotifyUserAuthentication();
            }
            
            return result;
        }
        public string GetAccessToken() => _tokenStorage.GetAccessToken() ?? string.Empty;

        public async Task<AuthResult> LoginAsync(string email, string password)
        {
            var result = await _apiService.HttpPOST<AuthResult>("Auth/Login", new { Email = email, Password = password });

            // DEBUG: Log the result - use Console.WriteLine so it shows in Output window
            Console.WriteLine($"[AuthService] LoginAsync - Result: Success={result?.Success}, HasToken={!string.IsNullOrEmpty(result?.AccessToken)}, TokenLength={result?.AccessToken?.Length ?? 0}");
            System.Diagnostics.Debug.WriteLine($"[AuthService] LoginAsync - Result: Success={result?.Success}, HasToken={!string.IsNullOrEmpty(result?.AccessToken)}, TokenLength={result?.AccessToken?.Length ?? 0}");

            if (result != null && result.Success && !string.IsNullOrEmpty(result.AccessToken))
            {
                // Store access token in shared scoped storage
                _tokenStorage.SetAccessToken(result.AccessToken);
                
                // DEBUG: Verify token was stored immediately
                var storedToken = _tokenStorage.GetAccessToken();
                Console.WriteLine($"[AuthService] LoginAsync - After SetAccessToken - Stored: {!string.IsNullOrEmpty(storedToken)}, Length: {storedToken?.Length ?? 0}, Same: {storedToken == result.AccessToken}");
                System.Diagnostics.Debug.WriteLine($"[AuthService] LoginAsync - After SetAccessToken - Stored: {!string.IsNullOrEmpty(storedToken)}, Length: {storedToken?.Length ?? 0}, Same: {storedToken == result.AccessToken}");

                // Notify authentication state change
                GetAuthStateProvider().NotifyUserAuthentication();

                StartRefreshTimer();
            }
            else
            {
                Console.WriteLine($"[AuthService] LoginAsync - NOT storing token - Result null: {result == null}, Success: {result?.Success}, Token empty: {string.IsNullOrEmpty(result?.AccessToken)}");
                System.Diagnostics.Debug.WriteLine($"[AuthService] LoginAsync - NOT storing token - Result null: {result == null}, Success: {result?.Success}, Token empty: {string.IsNullOrEmpty(result?.AccessToken)}");
            }

            return result ?? new AuthResult { Success = false, Message = "Invalid response from server" };
        }
        public async Task<AuthResult> LoginCompanyAsync(string email, string password)
        {
            var result = await _apiService.HttpPOST<AuthResult>("Auth/LoginCompany", new { Email = email, Password = password });
            if (result != null && result.Success && !string.IsNullOrEmpty(result.AccessToken))
            {
                _tokenStorage.SetAccessToken(result.AccessToken);
                GetAuthStateProvider().NotifyUserAuthentication();
            }
            return result;
        }
        public async Task<TokenDTO> RefreshTokenAsync()
        {
            try
            {
                var token = await _apiService.HttpPOST<TokenDTO>("Auth/RefreshToken", new { });

                if (!string.IsNullOrEmpty(token?.Token))
                {
                    _tokenStorage.SetAccessToken(token.Token);
                    GetAuthStateProvider().NotifyUserAuthentication();
                    StartRefreshTimer();
                }

                return token;
            }
            catch
            {
                _tokenStorage.ClearToken();
                return null;
            }
        }
        public async Task<AuthResult> LogoutAsync()
        {
            try
            {
                var result = await _apiService.HttpPOST<AuthResult>("Auth/Logout", new { });

                // Stop refresh timer
                _refreshTimer?.Dispose();
                _refreshTimer = null;

                // Clear access token from memory
                _tokenStorage.ClearToken();

                GetAuthStateProvider().NotifyUserLogout();

                return result;
            }
            catch
            {
                // Even if API call fails, clear local state
                _refreshTimer?.Dispose();
                _refreshTimer = null;
                _tokenStorage.ClearToken();
                
                return new AuthResult { Success = false, Message = "Logout failed" };
            }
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

        private void StartRefreshTimer()
        {
            var token = _tokenStorage.GetAccessToken();
            if (string.IsNullOrEmpty(token)) return;

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var expiry = jwtToken.ValidTo;
            var now = DateTime.UtcNow;

            // Refresh 1 minute before expiry
            var ms = (expiry - now - TimeSpan.FromMinutes(1)).TotalMilliseconds;
            if (ms <= 0) ms = 0;

            _refreshTimer?.Dispose();
            _refreshTimer = new Timer(async _ => await RefreshTokenAsync(), null, (int)ms, Timeout.Infinite);
        }

      
    }
}
