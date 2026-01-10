using Application.DTOs;
using Application.Features.Querys.Query;
using Domain.Entities;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Application.Features.Querys.Handler
{
    public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserProfileDTO?>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;

        public GetUserProfileQueryHandler(
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public async Task<UserProfileDTO?> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var userId = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
                return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return null;

            // Get CV file info if exists
            var cvFile = await _context.CVFiles
                .Where(cv => cv.UserId == userGuid)
                .OrderByDescending(cv => cv.UploadedAt)
                .FirstOrDefaultAsync(cancellationToken);

            return new UserProfileDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                LinkedIn = user.LinkedIn,
                CVFile = cvFile != null ? new CVFileInfoDTO
                {
                    FileName = cvFile.FileName,
                    FileType = cvFile.FileType,
                    UploadedAt = cvFile.UploadedAt
                } : null
            };
        }
    }
}
