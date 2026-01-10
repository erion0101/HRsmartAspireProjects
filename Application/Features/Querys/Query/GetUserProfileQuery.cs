using Application.DTOs;
using MediatR;

namespace Application.Features.Querys.Query
{
    public sealed record GetUserProfileQuery() : IRequest<UserProfileDTO?>;
}
