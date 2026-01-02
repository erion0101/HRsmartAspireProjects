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
                    AuthProvider.NotifyUserAuthentication();

                    if (!string.IsNullOrEmpty(ReturnUrl))
                        Navigation.NavigateTo(ReturnUrl);
                    else
                        Navigation.NavigateTo("/");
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
                var result = await AuthService.LoginAsync(loginModel.Email, loginModel.Password);

                if (result.Success)
                {
                    AuthProvider.NotifyUserAuthentication(); 
                    Navigation.NavigateTo("/job"); 
                }
                else
                {
                    
                    loginMessage = "Email or password is requaird";
                }
            }
            catch
            {
                loginMessage = "There was problem with server,Plase try later.";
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
