using Application.Features.Querys.Query;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Querys.Handler
{
    public sealed class GetAllJobTypesQueryHandler : IRequestHandler<GetAllJobTypesQuery, List<JobType>>
    {
        private readonly IJobTypeRepository _jobTypeRepository;

        public GetAllJobTypesQueryHandler(IJobTypeRepository jobTypeRepository)
        {
            _jobTypeRepository = jobTypeRepository;
        }

        public async Task<List<JobType>> Handle(GetAllJobTypesQuery request, CancellationToken cancellationToken)
        {
            return await _jobTypeRepository.GetAllAsync(cancellationToken);
        }
    }
}
