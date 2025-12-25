using Application.Features.Querys.Query;
using Domain.ValueObject;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Querys.Handler
{
    public class GetJobByIdQueryHandler : IRequestHandler<GetJobByIdQuery, GetJobLById>
    {
        private readonly IJobRepository _jobRepository;
        public GetJobByIdQueryHandler(IJobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }
        public async Task<GetJobLById> Handle(GetJobByIdQuery request, CancellationToken cancellationToken)
        {
            var job = await _jobRepository.GetJobLById(request.Id, cancellationToken);

            if (job == null)
                throw new KeyNotFoundException($"Job me Id {request.Id} nuk u gjet.");

            return job;
        }
    }
}
