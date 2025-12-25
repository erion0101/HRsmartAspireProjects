using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Domain.ValueObject;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class JobApplicationHandler : IRequestHandler<JobApplicationCommand, Result<Guid>>
    {
        private readonly IApplicationRepository _applicationRepository;
        public JobApplicationHandler(IApplicationRepository applicationRepository)
        {
            _applicationRepository = applicationRepository;
        }
        public async Task<Result<Guid>> Handle(JobApplicationCommand request, CancellationToken cancellationToken)
        {
            var jobApplication = new JobApplication
            {
                UserId = request.UserId,
                JobId = request.JobId,
            };
            await  _applicationRepository.CreateaJobApplication(jobApplication,cancellationToken);
            return  await Task.FromResult(Result<Guid>.Success(jobApplication.Id));
        }
    }
}
