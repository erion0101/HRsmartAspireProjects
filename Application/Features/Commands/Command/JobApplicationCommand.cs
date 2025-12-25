using Application.PipelineBehaviors;
using HRsmartAspireProject.Domain.Enum;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Command
{
    public record JobApplicationCommand : IRequest<Result<Guid>>
    {
        public Guid UserId { get; init; }
        public Guid JobId { get; init; }
    }
}
