using Application.DTOs;
using MediatR;

namespace Application.Features.Querys.Query
{
    public sealed record GetUserApplicationsQuery() : IRequest<List<UserApplicationDTO>>;
}
