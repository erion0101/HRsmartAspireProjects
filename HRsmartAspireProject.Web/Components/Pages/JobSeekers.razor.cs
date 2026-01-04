using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class JobSeekers : ComponentBase
    {
        [Inject] private IAuthService AuthService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private JobSeekerRegisterModel jobSeekerModel = new();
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
                var result = await AuthService.RegisterAsync(
                    jobSeekerModel.FirstName,
                    jobSeekerModel.LastName,
                    jobSeekerModel.Email,
                    jobSeekerModel.Password

                );

                if (result.Success)
                {
                    errorMessages.Clear();
                    message = "Account created successfully! Redirecting to login...";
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

        public class JobSeekerRegisterModel
        {
            [Required(ErrorMessage = "First Name is required.")]
            [StringLength(50, ErrorMessage = "First Name cannot exceed 50 characters.")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Last Name is required.")]
            [StringLength(50, ErrorMessage = "Last Name cannot exceed 50 characters.")]
            public string LastName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email format.")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required.")]
            //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
            //    ErrorMessage = "The password must have at least 8 characters, one uppercase letter, one number and one symbol.")]
            public string Password { get; set; } = string.Empty;
        }
    }
}

