using Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Querys.Query
{
    public sealed record GetRecommendedJobsQuery(Guid CandidateId)
            : IRequest<IEnumerable<RecommendedJobDto>>;
}
