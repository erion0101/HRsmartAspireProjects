
using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Commands.Command
{
    public record RegisterCommand
        (
         string FirstName,
        string LastName,
        string Email, 
        string Password
       ) 
        : IRequest<AuthResult>;
}
