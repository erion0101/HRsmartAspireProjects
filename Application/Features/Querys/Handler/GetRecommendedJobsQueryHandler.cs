using Application.DTOs;
using Application.Features.Querys.Query;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Features.Querys.Handler
{
    public sealed class GetRecommendedJobsQueryHandler
    : IRequestHandler<GetRecommendedJobsQuery, IEnumerable<RecommendedJobDto>>
    {
        private readonly IRecommendedJobRepository _recommended;

        public GetRecommendedJobsQueryHandler(IRecommendedJobRepository recommended)
        {
            _recommended = recommended;
        }

        public async Task<IEnumerable<RecommendedJobDto>> Handle(GetRecommendedJobsQuery request, CancellationToken cancellationToken)
        {
            var entities = await _recommended.GetForCandidateAsync(request.CandidateId, cancellationToken);
            return entities.Select(e => new RecommendedJobDto(
                e.JobId,
                e.Job.Title,
                e.OverallFit,
                JsonSerializer.Deserialize<List<string>>(e.MatchedSkillsJson) ?? new(),
                JsonSerializer.Deserialize<List<string>>(e.MissingSkillsJson) ?? new(),
                e.Reason));
        }
    }
}
