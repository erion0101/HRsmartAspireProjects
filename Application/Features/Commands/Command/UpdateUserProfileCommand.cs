using MediatR;

namespace Application.Features.Commands.Command
{
    public sealed record UpdateUserProfileCommand(string? PhoneNumber, string? LinkedIn) : IRequest<bool>;
}
