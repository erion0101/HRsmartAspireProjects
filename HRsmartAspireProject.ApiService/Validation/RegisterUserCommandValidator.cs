using Application.Features.Commands.Command;
using FluentValidation;

namespace HRsmartAspireProject.ApiService.Validation
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();

            //RuleFor(x => x.Password)
            //    .NotEmpty()
            //    .MinimumLength(8)
            //    .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            //    .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            //    .Matches("[0-9]").WithMessage("Password must contain at least one digit.");

            //RuleFor(x => x.Role)
            //    .NotEmpty()
            //    .Must(r => r.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
            //               r.Equals("Candidate", StringComparison.OrdinalIgnoreCase))
            //    .WithMessage("Role must be Admin or Candidate.");
        }
    }
}
