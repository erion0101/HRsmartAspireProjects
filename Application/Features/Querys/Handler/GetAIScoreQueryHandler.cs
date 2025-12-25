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
    public sealed class GetAIScoreQueryHandler
    : IRequestHandler<GetAIScoreQuery, AIScoreDto?>
    {
        private readonly IAIScoreRepository _scores;

        public GetAIScoreQueryHandler(IAIScoreRepository scores)
        {
            _scores = scores;
        }

        public async Task<AIScoreDto?> Handle(GetAIScoreQuery request, CancellationToken cancellationToken)
        {
            var entity = await _scores.GetByApplicationIdAsync(request.ApplicationId, cancellationToken);
            if (entity is null) return null;

            var matched = JsonSerializer.Deserialize<List<string>>(entity.MatchedSkillsJson) ?? new();
            var missing = JsonSerializer.Deserialize<List<string>>(entity.MissingSkillsJson) ?? new();

            return new AIScoreDto(
                entity.ApplicationId,
                entity.OverallScore,
                entity.SkillsMatchPercentage,
                matched,
                missing,
                entity.ExperienceScore,
                entity.EducationScore,
                entity.Summary,
                entity.Recommendation);
        }
    }
}
