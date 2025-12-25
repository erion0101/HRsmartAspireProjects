using Application.Features.Commands.Command;
using FluentValidation;

namespace HRsmartAspireProject.ApiService.Validation
{
    public class LoginUserCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}
