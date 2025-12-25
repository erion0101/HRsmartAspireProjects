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
    public sealed class GenerateRecommendedJobsCommandHandler
    : IRequestHandler<GenerateRecommendedJobsCommand, Result<IEnumerable<RecommendedJobDto>>>
    {
        private readonly IJobRepository _jobs;
        private readonly ICVFileRepository _cvFiles;
        private readonly IRecommendedJobRepository _recommended;
        private readonly IAIService _aiService;
        private readonly IUnitOfWork _uow;

        public GenerateRecommendedJobsCommandHandler(
            IJobRepository jobs,
            ICVFileRepository cvFiles,
            IRecommendedJobRepository recommended,
            IAIService aiService,
            IUnitOfWork uow)
        {
            _jobs = jobs;
            _cvFiles = cvFiles;
            _recommended = recommended;
            _aiService = aiService;
            _uow = uow;
        }

        public async Task<Result<IEnumerable<RecommendedJobDto>>> Handle(GenerateRecommendedJobsCommand request, CancellationToken cancellationToken)
        {
            var cv = await _cvFiles.GetByUserIdAsync(request.CandidateId, cancellationToken);
            if (cv is null)
            {
                return Result<IEnumerable<RecommendedJobDto>>.Failure("CV not uploaded.");
            }

            var allJobs = await _jobs.GetJobList(cancellationToken);
            var aiJobs = allJobs.Select(j => (j.Id, j.Title, j.DepartamentName));
            var aiResult = await _aiService.GetRecommendedJobsAsync(cv.CvFile, (IEnumerable<(Guid JobId, string Title, string Description)>)aiJobs, cancellationToken);


            var entities = aiResult.RecommendedJobs.Select(r => new RecommendedJob
            {
                Id = Guid.NewGuid(),
                CandidateId = request.CandidateId,
                JobId = r.JobId,
                OverallFit = r.OverallFit,
                MatchedSkillsJson = JsonSerializer.Serialize(r.SkillsMatched),
                MissingSkillsJson = JsonSerializer.Serialize(r.SkillsMissing),
                Reason = r.Reason
            }).ToList();

            await _recommended.ReplaceForCandidateAsync(request.CandidateId, entities, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            var dtos = entities.Select(e => new RecommendedJobDto(
                e.JobId,
                allJobs.First(j => j.Id == e.JobId).Title,
                e.OverallFit,
                JsonSerializer.Deserialize<List<string>>(e.MatchedSkillsJson) ?? new(),
                JsonSerializer.Deserialize<List<string>>(e.MissingSkillsJson) ?? new(),
                e.Reason));

            return Result<IEnumerable<RecommendedJobDto>>.Success(dtos);
        }
    }

}
