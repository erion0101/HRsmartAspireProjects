using Application.Features.Commands.Command;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Application.Features.Commands.Handler
{
    public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, bool>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UpdateUserProfileCommandHandler(
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;
                var userId = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
                
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
                {
                    Console.WriteLine($"[UpdateUserProfileCommandHandler] Invalid or missing user ID");
                    return false;
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    Console.WriteLine($"[UpdateUserProfileCommandHandler] User not found: {userId}");
                    return false;
                }

                bool userChanged = false;

                // Update PhoneNumber (allow null/empty to clear it)
                if (request.PhoneNumber != user.PhoneNumber)
                {
                    user.PhoneNumber = request.PhoneNumber;
                    userChanged = true;
                }

                // Update LinkedIn in ApplicationUser
                if (request.LinkedIn != user.LinkedIn)
                {
                    user.LinkedIn = request.LinkedIn;
                    userChanged = true;
                }

                if (userChanged)
                {
                    var updateResult = await _userManager.UpdateAsync(user);
                    if (!updateResult.Succeeded)
                    {
                        Console.WriteLine($"[UpdateUserProfileCommandHandler] Failed to update user: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");
                        return false;
                    }
                    Console.WriteLine($"[UpdateUserProfileCommandHandler] User profile updated successfully - PhoneNumber: {request.PhoneNumber != null}, LinkedIn: {request.LinkedIn != null}");
                }
                else
                {
                    Console.WriteLine($"[UpdateUserProfileCommandHandler] No changes detected");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateUserProfileCommandHandler] Error: {ex.Message}");
                Console.WriteLine($"[UpdateUserProfileCommandHandler] StackTrace: {ex.StackTrace}");
                return false;
            }
        }
    }
}
