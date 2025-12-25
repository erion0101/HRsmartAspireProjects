using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using Microsoft.AspNetCore.Components;

namespace HRsmartAspireProject.Web.Services.Service
{
    public class TokenRefreshService
    {
        private readonly IApiService _apiService;
        private readonly NavigationManager _navigation;
        private Timer _timer;

        public TokenRefreshService(IApiService apiService, NavigationManager navigation)
        {
            _apiService = apiService;
            _navigation = navigation;

            // Kontrollo çdo 5 minuta
            _timer = new Timer(async _ => await RefreshToken(), null, TimeSpan.Zero, TimeSpan.FromMinutes(5));
        }

        private async Task RefreshToken()
        {
            try
            {
                var result = await _apiService.HttpPOST<AuthResult>("auth/refresh-token", null);
                if (!result.Success)
                {
                    // Nëse dështoi, redirect te login
                    _navigation.NavigateTo("/login");
                }
                // Access token cookie rinovohet në API, nuk ka nevojë të menaxhohet në client
            }
            catch
            {
                _navigation.NavigateTo("/login");
            }
        }

        public async ValueTask DisposeAsync()
        {
            _timer?.Dispose();
        }
    }
}
