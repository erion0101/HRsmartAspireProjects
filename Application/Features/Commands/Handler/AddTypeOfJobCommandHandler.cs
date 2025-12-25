using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class AddTypeOfJobCommandHandler : IRequestHandler<AddTypeOfJobCommand, Result<Guid>>
    {
        private readonly IJobTypeRepository _jobTypeRepository;
        public AddTypeOfJobCommandHandler(IJobTypeRepository jobTypeRepository)
        {
            _jobTypeRepository = jobTypeRepository;
        }
        public async Task<Result<Guid>> Handle(AddTypeOfJobCommand request, CancellationToken cancellationToken)
        {
            var item = new JobType
            {
                Name = request.TypeName
            };
            await _jobTypeRepository.AddJobTypeAsync(item);
            return Result<Guid>.Success(item.Id);
        }
    }
}
