using MediatR;

namespace Application.Features.Commands.Command
{
    public sealed record DeleteApplicationCommand(Guid ApplicationId) : IRequest<bool>;
}
