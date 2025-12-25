using Application.PipelineBehaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Querys.Query
{
    public record HasUserAppliedQuery(Guid UserId,Guid JobId) : IRequest<bool>
    {

    }
}
