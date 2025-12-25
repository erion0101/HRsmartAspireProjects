using Application.Features.Commands.Command;
using FluentValidation;

namespace HRsmartAspireProject.ApiService.Validation
{
    public class CreateJobCommandValidator : AbstractValidator<AddJobCommand>
    {
        public CreateJobCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.DepartamentId).NotEmpty();
            RuleFor(x => x.Location).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).NotEmpty();
        }
    }
}
