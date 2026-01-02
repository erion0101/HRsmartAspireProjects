using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Domain.Interfaces;
using Domain.ValueObject;
using HRsmartAspireProject.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class AddResultOfJobHandler : IRequestHandler<AddResultOfJobCommand, Result<Guid>>
    {
        private readonly IJobAiResultRepository _jobAiResultRepository;
        public AddResultOfJobHandler(IJobAiResultRepository jobAiResultRepository)
        {
            _jobAiResultRepository = jobAiResultRepository;
        }
        public async Task<Result<Guid>> Handle(AddResultOfJobCommand request, CancellationToken cancellationToken)
        {
            var jobAiResult = new JobAIResultObject
            {
                ApplicationId = request.ApplicationId,
                MatchScore = request.MatchScore,
                Summary = request.Summary,
                MissingSkills = request.MissingSkills ?? new List<string>(),
                MatchedSkills = request.MatchedSkills ?? new List<MatchedSkillObject>()
            };
            
            var resultId = await _jobAiResultRepository.AddAsync(jobAiResult, cancellationToken);
            return Result<Guid>.Success(resultId);
        }
    }
}