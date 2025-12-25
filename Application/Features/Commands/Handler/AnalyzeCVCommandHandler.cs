using Application.DTOs;
using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Application.Services.IServices;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public sealed class AnalyzeCVCommandHandler
     : IRequestHandler<AnalyzeCVCommand, Result<AIScoreDto>>
    {
        private readonly IApplicationRepository _applications;
        private readonly ICVFileRepository _cvFiles;
        private readonly IAIScoreRepository _scores;
        private readonly IAIService _aiService;
        private readonly IUnitOfWork _uow;

        public AnalyzeCVCommandHandler(
            IApplicationRepository applications,
            ICVFileRepository cvFiles,
            IAIScoreRepository scores,
            IAIService aiService,
            IUnitOfWork uow)
        {
            _applications = applications;
            _cvFiles = cvFiles;
            _scores = scores;
            _aiService = aiService;
            _uow = uow;
        }

        public async Task<Result<AIScoreDto>> Handle(AnalyzeCVCommand request, CancellationToken cancellationToken)
        {
            var application = await _applications.GetWithUserAndJobAsync(request.ApplicationId, cancellationToken);
            if (application is null)
            {
                return Result<AIScoreDto>.Failure("Application not found.");
            }

            var cv = await _cvFiles.GetByUserIdAsync(application.UserId, cancellationToken);
            if (cv is null)
            {
                return Result<AIScoreDto>.Failure("CV not uploaded.");
            }

            var aiResult = await _aiService.AnalyzeCvAsync(
                cv.CvFile,
                application.Job.Description.Requirements,
                cancellationToken);

            var entity = new AIScore
            {
                Id = Guid.NewGuid(),
                ApplicationId = application.Id,
                OverallScore = aiResult.OverallScore,
                SkillsMatchPercentage = aiResult.Skills.MatchPercentage,
                MatchedSkillsJson = JsonSerializer.Serialize(aiResult.Skills.MatchedSkills),
                MissingSkillsJson = JsonSerializer.Serialize(aiResult.Skills.MissingSkills),
                ExperienceScore = aiResult.ExperienceScore,
                EducationScore = aiResult.EducationScore,
                Summary = aiResult.Summary,
                Recommendation = aiResult.Recommendation
            };

            await _scores.AddAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            var dto = new AIScoreDto(
                application.Id,
                entity.OverallScore,
                entity.SkillsMatchPercentage,
                aiResult.Skills.MatchedSkills,
                aiResult.Skills.MissingSkills,
                entity.ExperienceScore,
                entity.EducationScore,
                entity.Summary,
                entity.Recommendation);

            return Result<AIScoreDto>.Success(dto);
        }
    }

}
