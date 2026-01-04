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

            // Merr refresh token nga cookie
            httpContext.Request.Cookies.TryGetValue("refresh_token", out var refreshToken);

            if (!string.IsNullOrEmpty(refreshToken))
            {
                var hashedToken = TokenHasher.HashToken(refreshToken);

                // Gjej user sipas hashed token
                var user = await _userManager.Users
                    .SingleOrDefaultAsync(u => u.RefreshToken == hashedToken, cancellationToken);

                if (user != null)
                {
                    // Revoke token dhe reset fushat e lidhura
                    user.RefreshToken = null;
                    user.RefreshTokenExpiry = null;
                    user.RefreshTokenIp = null;
                    user.RefreshTokenUserAgent = null;

                    await _userManager.UpdateAsync(user);
                }
            }

            // Fshi vetem refresh token cookie
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(-1)
            };

            httpContext.Response.Cookies.Append("refresh_token", "", cookieOptions);

            return new AuthResult(true, "Logged out successfully", null, null);
        }
    }

}
