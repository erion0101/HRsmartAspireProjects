using Domain.Entities;
using MediatR;

namespace Application.Features.Querys.Query
{
    public sealed record GetAllDepartmentsQuery() : IRequest<List<Departament>>;
}
