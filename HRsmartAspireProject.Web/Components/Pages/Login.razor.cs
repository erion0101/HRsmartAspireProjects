using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class Login : ComponentBase
    {
        private LoginModel loginModel = new();
        private RegisterModel registerModel = new();
        private string loginMessage;
        private bool showRegister = false;
        private string loginType = "candidate"; // Default to candidate login

        [Inject] private IAuthService AuthService { get; set; }
        [Inject] private NavigationManager Navigation { get; set; }
        [Inject] private JwtAuthenticationStateProvider AuthProvider { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public string? ReturnUrl { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public string? Mode { get; set; }

        protected override void OnInitialized()
        {
            // Check if Mode query parameter is set to "register"
            if (Mode == "register")
            {
                showRegister = true;
            }
            else
            {
                showRegister = false; // Default to login form
            }
        }

        private void ToggleForm(bool showRegisterForm)
        {
            showRegister = showRegisterForm;
            loginMessage = string.Empty; 
        }

        private void SetLoginType(string type)
        {
            loginType = type;
            loginMessage = string.Empty;
        }
        private async Task HandleRegister()
        {
            loginMessage = string.Empty;
            try
            {
                var result = await AuthService.RegisterAsync(registerModel.Email, registerModel.Password, registerModel.FirstName, registerModel.LastName);
                if (result.Success)
                {
                    // Notify authentication state change
                    AuthProvider.NotifyUserAuthentication();
                    
                    // Wait a bit longer to ensure state propagation in Blazor Server
                    await Task.Delay(200);
                    
                    // Force UI update before navigation
                    await InvokeAsync(StateHasChanged);

                    if (!string.IsNullOrEmpty(ReturnUrl))
                        Navigation.NavigateTo(ReturnUrl, forceLoad: false);
                    else
                        Navigation.NavigateTo("/", forceLoad: false);
                }
                else
                {
                    loginMessage = result.Message;
                }   
            }
            catch
            {
                loginMessage = $"There was problem with server,Plase try later";
            }
        }

        private async Task HandleLogin()
        {
            loginMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(loginModel.Email))
            {
                loginMessage = "Email është i detyrueshëm!";
                return;
            }

            if (string.IsNullOrWhiteSpace(loginModel.Password))
            {
                loginMessage = "Password është i detyrueshëm!";
                return;
            }

            try
            {
                AuthResult result;
                
                // Call appropriate login method based on login type
                if (loginType == "company")
                {
                    result = await AuthService.LoginCompanyAsync(loginModel.Email, loginModel.Password);
                    if (result.Success)
                    {
                        // DEBUG: Verify token in result
                        #if DEBUG
                        System.Diagnostics.Debug.WriteLine($"[Login] HandleLogin - Result Success: {result.Success}, HasToken: {!string.IsNullOrEmpty(result.AccessToken)}, TokenLength: {result.AccessToken?.Length ?? 0}");
                        #endif
                        
                        // CRITICAL: Ensure token is stored before notifying
                        // The token should already be stored in AuthService.LoginCompanyAsync
                        // But we verify and notify here as well
                        
                        // Small delay to ensure token storage is complete
                        await Task.Delay(50);
                        
                        // Notify authentication state change
                        AuthProvider.NotifyUserAuthentication();
                        
                        // Wait for state propagation in Blazor Server
                        await Task.Delay(300);
                        
                        // Force UI update before navigation
                        await InvokeAsync(StateHasChanged);
                        
                        // Navigate WITHOUT forceLoad to maintain SignalR connection and service scope
                        Navigation.NavigateTo("/hr-dashboard", forceLoad: false); 
                    }
                    else
                    {
                        #if DEBUG
                        System.Diagnostics.Debug.WriteLine($"[Login] HandleLogin - Login FAILED - Success: {result?.Success}, Message: {result?.Message}");
                        #endif
                        
                        loginMessage = result?.Message ?? "Email or password is incorrect";
                    }
                }
                else // candidate login
                {
                    result = await AuthService.LoginAsync(loginModel.Email, loginModel.Password);
                    if (result.Success)
                    {
                        // DEBUG: Verify token in result
                        #if DEBUG
                        System.Diagnostics.Debug.WriteLine($"[Login] HandleLogin (Candidate) - Result Success: {result.Success}, HasToken: {!string.IsNullOrEmpty(result.AccessToken)}, TokenLength: {result.AccessToken?.Length ?? 0}");
                        #endif
                        
                        // CRITICAL: Ensure token is stored before notifying
                        // The token should already be stored in AuthService.LoginAsync
                        // But we verify and notify here as well
                        
                        // Small delay to ensure token storage is complete
                        await Task.Delay(50);
                        
                        // Notify authentication state change
                        AuthProvider.NotifyUserAuthentication();
                        
                        // Wait for state propagation in Blazor Server
                        await Task.Delay(300);
                        
                        // Force UI update before navigation
                        await InvokeAsync(StateHasChanged);
                        
                        // Navigate to candidate dashboard or home page
                        if (!string.IsNullOrEmpty(ReturnUrl))
                        {
                            Navigation.NavigateTo(ReturnUrl, forceLoad: false);
                        }
                        else
                        {
                            Navigation.NavigateTo("/", forceLoad: false);
                        }
                    }
                    else
                    {
                        #if DEBUG
                        System.Diagnostics.Debug.WriteLine($"[Login] HandleLogin (Candidate) - Login FAILED - Success: {result?.Success}, Message: {result?.Message}");
                        #endif
                        
                        loginMessage = result?.Message ?? "Email or password is incorrect";
                    }
                }

               
            }
            catch (Exception ex)
            {
                loginMessage = $"There was problem with server, Please try later. Error: {ex.Message}";
            }
        }
        public class RegisterModel
        {
            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email format.")]
            public string Email { get; set; }
            [Required(ErrorMessage = "Password është i detyrueshëm!")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
        ErrorMessage = "The password must have at least 8 characters, one uppercase letter, one number and one symbol.")]
            public string Password { get; set; }
            [Required(ErrorMessage = "FirstName is required.")]
            public string FirstName { get; set; }
            [Required(ErrorMessage = "LastName is required.")]
            public string LastName { get; set; }
        }

        public class LoginModel
        {
            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email format.")]
            public string Email { get; set; } = string.Empty;
            [Required(ErrorMessage = "Password është i detyrueshëm!")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
        ErrorMessage = "The password must have at least 8 characters, one uppercase letter, one number and one symbol.")]
            public string Password { get; set; } = string.Empty;
        }
    }
}
