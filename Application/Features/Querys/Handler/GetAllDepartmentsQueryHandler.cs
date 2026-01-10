using Application.Features.Querys.Query;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Querys.Handler
{
    public sealed class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, List<Departament>>
    {
        private readonly IDepartamentReposiotry _departamentRepository;

        public GetAllDepartmentsQueryHandler(IDepartamentReposiotry departamentRepository)
        {
            _departamentRepository = departamentRepository;
        }

        public async Task<List<Departament>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            return await _departamentRepository.GetAllAsync(cancellationToken);
        }
    }
}
