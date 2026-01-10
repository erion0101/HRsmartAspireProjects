using Domain.Entities;
using MediatR;

namespace Application.Features.Querys.Query
{
    public sealed record GetAllJobTypesQuery() : IRequest<List<JobType>>;
}
