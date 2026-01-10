using Application.DTOs;
using Application.Features.Querys.Query;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Application.Features.Querys.Handler
{
    public class GetCompanyByUserIdQueryHandler : IRequestHandler<GetCompanyByUserIdQuery, CompanyInfoDTO?>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Infrastruction.dbContext.ApplicationDbContext _context;

        public GetCompanyByUserIdQueryHandler(
            IHttpContextAccessor httpContextAccessor,
            Infrastruction.dbContext.ApplicationDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public async Task<CompanyInfoDTO?> Handle(GetCompanyByUserIdQuery request, CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var userId = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
                return null;

            var company = await _context.Company
                .Where(c => c.OwnerUserId == userGuid)
                .Select(c => new CompanyInfoDTO
                {
                    Id = c.ID,
                    CompanyName = c.CompanyName
                })
                .FirstOrDefaultAsync(cancellationToken);

            return company;
        }
    }
}
