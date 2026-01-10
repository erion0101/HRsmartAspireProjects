using Application.Features.Commands.Command;
using Domain.Entities;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Application.Features.Commands.Handler
{
    public class DeleteApplicationCommandHandler : IRequestHandler<DeleteApplicationCommand, bool>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteApplicationCommandHandler(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> Handle(DeleteApplicationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;
                var userId = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
                
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
                {
                    Console.WriteLine($"[DeleteApplicationCommandHandler] Invalid or missing user ID");
                    return false;
                }

                // Get application and verify it belongs to the logged in user
                // Include AIScore to handle cascade delete properly
                var application = await _context.Applications
                    .Include(a => a.AIScore)
                        .ThenInclude(ai => ai.MatchedSkills)
                    .Include(a => a.AIScore)
                        .ThenInclude(ai => ai.MissingSkills)
                    .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && a.UserId == userGuid, cancellationToken);

                if (application == null)
                {
                    Console.WriteLine($"[DeleteApplicationCommandHandler] Application not found or doesn't belong to user");
                    return false;
                }

                // Delete related JobMatchResult and its skills if exists
                // EF Core should handle cascade deletes, but we'll do it explicitly to be safe
                if (application.AIScore != null)
                {
                    var aiScoreId = application.AIScore.Id;
                    
                    // Delete MatchedSkills
                    var matchedSkills = await _context.Set<MatchedSkill>()
                        .Where(ms => ms.JobMatchResultId == aiScoreId)
                        .ToListAsync(cancellationToken);
                    if (matchedSkills.Any())
                    {
                        _context.Set<MatchedSkill>()
                            .RemoveRange(matchedSkills);
                    }
                    
                    // Delete MissingSkills
                    var missingSkills = await _context.Set<MissingSkill>()
                        .Where(ms => ms.JobMatchResultId == aiScoreId)
                        .ToListAsync(cancellationToken);
                    if (missingSkills.Any())
                    {
                        _context.Set<MissingSkill>()
                            .RemoveRange(missingSkills);
                    }
                    
                    // Delete JobMatchResult
                    _context.Set<HRsmartAspireProject.Domain.Entities.JobMatchResult>()
                        .Remove(application.AIScore);
                }

                // Delete the application
                _context.Applications.Remove(application);
                await _context.SaveChangesAsync(cancellationToken);

                Console.WriteLine($"[DeleteApplicationCommandHandler] Application {request.ApplicationId} deleted successfully");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteApplicationCommandHandler] Error: {ex.Message}");
                Console.WriteLine($"[DeleteApplicationCommandHandler] StackTrace: {ex.StackTrace}");
                return false;
            }
        }
    }
}
