using Application.DTOs;
using Application.Extension;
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
    public class AddJobCommandHandler : IRequestHandler<AddJobCommand, Result<Guid>>
    {
        private readonly IJobRepository _jobRepository;
        public AddJobCommandHandler(IJobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }
        public async Task<Result<Guid>> Handle(AddJobCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var addedJob = new AddJob
                {
                    CompanyID = request.CompanyID,
                    Title = request.Title,
                    Location = request.Location,
                    EmploymentType = request.EmploymentType,
                    MinSalary = request.MinSalary,
                    MaxSalary = request.MaxSalary,
                    PostedAt = request.PostedAt,
                    IsActive = request.IsActive,
                    DepartamentId = request.DepartamentId,
                    JobTypeId = request.JobTypeId,
                    Description = Mapping.MapingDescription(request.Description)
                };

                await _jobRepository.AddAsync(addedJob, cancellationToken);

                return Result<Guid>.Success(addedJob.JobId);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Failure(ex.Message);
            }

        }

    }
}
