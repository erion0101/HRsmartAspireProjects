using Application.DTOs;
using MediatR;

namespace Application.Features.Querys.Query
{
    public sealed record GetJobsWithApplicantsQuery() : IRequest<List<JobWithApplicantsDTO>>;
}
