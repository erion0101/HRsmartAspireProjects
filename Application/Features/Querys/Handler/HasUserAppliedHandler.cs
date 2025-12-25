using Application.Features.Querys.Query;
using Application.PipelineBehaviors;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Querys.Handler
{
    public class HasUserAppliedHandler : IRequestHandler<HasUserAppliedQuery, bool>
    {
        private readonly IApplicationRepository _applicationRepository;

        public HasUserAppliedHandler(IApplicationRepository applicationRepository)
        {
            _applicationRepository = applicationRepository;
        }

        public Task<bool> Handle(HasUserAppliedQuery request, CancellationToken cancellationToken)
        {
            var hasApplied = _applicationRepository.HasUserApplied(request.UserId, request.JobId);
            return hasApplied;
        }
    }
}
