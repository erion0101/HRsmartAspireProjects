using Application.DTOs;
using MediatR;

namespace Application.Features.Querys.Query
{
    public sealed record GetCompanyByUserIdQuery() : IRequest<CompanyInfoDTO?>;
}
