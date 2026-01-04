using HRsmartAspireProject.Web.ConnetionsWithAPI;
using HRsmartAspireProject.Web.DATAdto;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class Employers : ComponentBase
    {
        [Inject] private IApiService ApiService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private EmployerRegisterModel employerModel = new();
        private bool isSubmitting = false;
        private string message = string.Empty;
        private List<ErrorMessage> errorMessages = new();

        private class ErrorMessage
        {
            public Guid Id { get; set; } = Guid.NewGuid();
            public string Text { get; set; } = string.Empty;
        }

        private void CloseErrorMessage(Guid errorId)
        {
            errorMessages.RemoveAll(e => e.Id == errorId);
        }

        private void CloseAllErrors()
        {
            errorMessages.Clear();
        }

        private void HandleInvalidSubmit(EditContext editContext)
        {
            var validationMessages = editContext.GetValidationMessages();
            errorMessages.Clear();
            
            foreach (var validationMessage in validationMessages)
            {
                errorMessages.Add(new ErrorMessage { Text = validationMessage });
            }
        }

        private async Task HandleRegister()
        {
            isSubmitting = true;
            message = string.Empty;

            try
            {
                var request = new RegisterCompanyRequest
                {
                    Email = employerModel.Email,
                    Password = employerModel.Password,
                    CompanyName = employerModel.CompanyName,
                    CompanyWebURL = employerModel.CompanyWebURL,
                    CompanyAdress = employerModel.CompanyAddress,
                    CompanyPostCode = employerModel.CompanyPostCode ?? 0,
                    CompanyDescription = employerModel.CompanyDescription
                };

                var result = await ApiService.HttpPOST<AuthResult>("Auth/RegisterCompany", request);

                if (result.Success)
                {
                    errorMessages.Clear();
                    message = "Company registered successfully! Redirecting to login...";
                    await Task.Delay(2000);
                    Navigation.NavigateTo("/login");
                }
                else
                {
                    errorMessages.Clear();
                    errorMessages.Add(new ErrorMessage { Text = result.Message ?? "Registration failed. Please try again." });
                }
            }
            catch (Exception ex)
            {
                errorMessages.Clear();
                errorMessages.Add(new ErrorMessage { Text = $"There was a problem with the server. Please try later. Error: {ex.Message}" });
            }
            finally
            {
                isSubmitting = false;
            }
        }

        public class EmployerRegisterModel
        {
            [Required(ErrorMessage = "Company Name is required.")]
            [StringLength(100, ErrorMessage = "Company Name cannot exceed 100 characters.")]
            public string CompanyName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email format.")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required.")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
                ErrorMessage = "The password must have at least 8 characters, one uppercase letter, one number and one symbol.")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Company Website URL is required.")]
            [Url(ErrorMessage = "Please enter a valid URL (e.g., https://www.example.com)")]
            public string CompanyWebURL { get; set; } = string.Empty;

            [Required(ErrorMessage = "Company Address is required.")]
            [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
            public string CompanyAddress { get; set; } = string.Empty;

            [Required(ErrorMessage = "Postal Code is required.")]
            [Range(1, 999999, ErrorMessage = "Please enter a valid postal code.")]
            public int? CompanyPostCode { get; set; }

            [StringLength(1000, ErrorMessage = "Company Description cannot exceed 1000 characters.")]
            public string CompanyDescription { get; set; } = string.Empty;
        }

        private class RegisterCompanyRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string CompanyName { get; set; } = string.Empty;
            public string CompanyWebURL { get; set; } = string.Empty;
            public string CompanyAdress { get; set; } = string.Empty;
            public int CompanyPostCode { get; set; }
            public string CompanyDescription { get; set; } = string.Empty;
        }
    }
}
