using Application.DTOs;
using Application.Features.Querys.Query;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Application.Features.Querys.Handler
{
    public class GetUserApplicationsQueryHandler : IRequestHandler<GetUserApplicationsQuery, List<UserApplicationDTO>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;

        public GetUserApplicationsQueryHandler(
            IHttpContextAccessor httpContextAccessor,
            ApplicationDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public async Task<List<UserApplicationDTO>> Handle(GetUserApplicationsQuery request, CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var userId = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
                return new List<UserApplicationDTO>();

            var applications = await _context.Applications
                .Include(a => a.Job)
                    .ThenInclude(j => j.Company)
                .Include(a => a.AIScore)
                .Where(a => a.UserId == userGuid)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync(cancellationToken);

            return applications.Select(app => new UserApplicationDTO
            {
                ApplicationId = app.Id,
                JobId = app.JobId,
                JobTitle = app.Job?.Title ?? "Unknown",
                CompanyName = app.Job?.Company?.CompanyName ?? "Unknown",
                Location = app.Job?.Location ?? "Unknown",
                EmploymentType = app.Job?.EmploymentType ?? "Unknown",
                AppliedAt = app.AppliedAt,
                MatchScore = app.AIScore?.MatchScore
            }).ToList();
        }
    }
}
