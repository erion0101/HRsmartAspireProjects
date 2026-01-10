using Application.DTOs;
using Application.Extension;
using Application.Features.Commands.Command;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, AuthResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogoutCommandHandler(
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AuthResult> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
                return new AuthResult(false, "Logout failed", null, null);

            // Get user from JWT claims (user is authenticated via access token)
            ApplicationUser? user = null;
            
            if (httpContext.User?.Identity?.IsAuthenticated == true)
            {
                var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                {
                    user = await _userManager.FindByIdAsync(userId);
                }
            }

            // Clear refresh token from database if user found
            if (user != null)
            {
                // Revoke refresh token and reset related fields
                user.RefreshToken = null;
                user.RefreshTokenExpiry = null;
                user.RefreshTokenIp = null;
                user.RefreshTokenUserAgent = null;

                await _userManager.UpdateAsync(user);
            }

            // Note: Access token is stored in memory on the client side and will be cleared there
            // Refresh token is stored in database and has been cleared above

            return new AuthResult(true, "Logged out successfully", null, null);
        }
    }

}
