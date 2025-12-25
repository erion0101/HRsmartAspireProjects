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
                return new AuthResult(false, "No HttpContext", null, null);

            var refreshToken = httpContext.Request.Cookies["refresh_token"];
            if (string.IsNullOrEmpty(refreshToken))
                return new AuthResult(false, "No refresh token found", null, null);

            var hashedToken = TokenHasher.HashToken(refreshToken);

            // 3️⃣ Gjej user sipas hashed token
            var user = await _userManager.Users
                .SingleOrDefaultAsync(u => u.RefreshToken == hashedToken, cancellationToken);

            if (user != null)
            {
                user.RefreshToken = null;
                user.RefreshTokenIp = null;
                user.RefreshTokenExpiry = null;
                await _userManager.UpdateAsync(user);
            }

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTimeOffset.UtcNow.AddDays(-1), // fshin cookie
                SameSite = SameSiteMode.Strict
            };

            httpContext.Response.Cookies.Append("access_token", "", cookieOptions);
            httpContext.Response.Cookies.Append("refresh_token", "", cookieOptions);

            return new AuthResult(true, "Logged out successfully", null, null);
        }
    }

}
