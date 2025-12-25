using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Command
{
    public record LoginCommand(string Email, string Password) : IRequest<AuthResult>;
}
