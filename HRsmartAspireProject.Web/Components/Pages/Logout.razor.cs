using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using HRsmartAspireProject.Web.Services.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class Logout : ComponentBase
    {
        private string logoutMessage = "We're logging you out...";
        private string errorMessage = string.Empty;
        private bool isLoggingOut = false;
        private bool logoutSuccess = false;

        [Inject] private IAuthService AuthService { get; set; }
        [Inject] private NavigationManager Navigation { get; set; }
        [Inject] private JwtAuthenticationStateProvider AuthProvider { get; set; }
        [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; }
        [Inject] private TokenStorageService TokenStorage { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool? AutoLogout { get; set; }

        protected override async Task OnInitializedAsync()
        {
            // Check if user is authenticated
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var isAuthenticated = authState.User.Identity?.IsAuthenticated ?? false;
            
            // If user is not authenticated and AutoLogout is true, just redirect to login
            // (no need to call logout API if already logged out)
            if (!isAuthenticated && (AutoLogout ?? true))
            {
                Navigation.NavigateTo("/login", forceLoad: false);
                return;
            }

            // If AutoLogout is true or not specified, automatically log out
            if (AutoLogout ?? true)
            {
                await HandleLogout();
            }
            else
            {
                logoutMessage = "Confirm your logout";
            }
        }

        private async Task HandleLogout()
        {
            isLoggingOut = true;
            logoutMessage = "Logging out...";
            errorMessage = string.Empty;
            
            // Force UI update
            await InvokeAsync(StateHasChanged);

            try
            {
                // Clear access token from memory immediately (safety measure)
                TokenStorage.ClearToken();
                
                // Call logout service (this will also clear token, but we do it here as backup)
                var result = await AuthService.LogoutAsync();

                // Ensure token is cleared even if service call succeeded but didn't clear it
                TokenStorage.ClearToken();

                if (result?.Success == true)
                {
                    logoutSuccess = true;
                    logoutMessage = "You have been successfully logged out.";
                    
                    // Wait a moment to show success message
                    await Task.Delay(1500);
                    
                    // Navigate to login page
                    Navigation.NavigateTo("/", forceLoad: false);
                }
                else
                {
                    errorMessage = result?.Message ?? "Logout failed. Please try again.";
                    logoutMessage = "Logout failed";
                    isLoggingOut = false;
                }
            }
            catch (Exception ex)
            {
                // Even if API call fails, ensure token is cleared from memory
                TokenStorage.ClearToken();
                AuthProvider.NotifyUserLogout();
                
                errorMessage = $"An error occurred during logout: {ex.Message}";
                logoutMessage = "Logout error";
                isLoggingOut = false;
            }
            finally
            {
                await InvokeAsync(StateHasChanged);
            }
        }

        private void CancelLogout()
        {
            // Navigate back to home or previous page
            Navigation.NavigateTo("/", forceLoad: false);
        }

        private void NavigateToLogin()
        {
            Navigation.NavigateTo("/login", forceLoad: false);
        }
    }
}

