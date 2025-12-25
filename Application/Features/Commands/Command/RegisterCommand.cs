
using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Commands.Command
{
    public record RegisterCommand(string Email, string Password, string FirstName, string LastName) : IRequest<AuthResult>;
}
