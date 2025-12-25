using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using System;
using System.Collections.Generic;

namespace Application.Features.Commands.Command
{
    // Ensure this implements IRequest<Result<IEnumerable<RecommendedJobDto>>>
    public sealed record GenerateRecommendedJobsCommand : IRequest<Result<IEnumerable<RecommendedJobDto>>>
    {
        public GenerateRecommendedJobsCommand(Guid candidateId)
        {
            CandidateId = candidateId;
        }

        public Guid CandidateId { get; init; }
    }
}
