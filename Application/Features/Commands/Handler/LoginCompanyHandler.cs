using Application.DTOs;
using Application.Extension;
using Application.Features.Commands.Command;
using Application.Services.IServices;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class LoginCompanyHandler : IRequestHandler<LoginCompanyCommand, AuthResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwt;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoginAttemptService _loginAttemptService;

        public LoginCompanyHandler(
            UserManager<ApplicationUser> userManager,
            IJwtService jwt,
            IHttpContextAccessor httpContextAccessor,
            LoginAttemptService loginAttemptService)
        {
            _userManager = userManager;
            _jwt = jwt;
            _httpContextAccessor = httpContextAccessor;
            _loginAttemptService = loginAttemptService;
        }
        public async Task<AuthResult> Handle(LoginCompanyCommand request, CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var ip = httpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            if (_loginAttemptService.IsBlocked(ip))
                return new AuthResult(false, "Too many login attempts. Try again later.", null, null);

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                _loginAttemptService.AddAttempt(ip);
                return new AuthResult(false, "User not found", null, null);
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Contains("Company"))
            {
                _loginAttemptService.AddAttempt(ip);
                return new AuthResult(false, "Not a company account", null, null);
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
            {
                _loginAttemptService.AddAttempt(ip);
                return new AuthResult(false, "Invalid password", null, null);
            }

            _loginAttemptService.ResetAttempts(ip);

            // 5️⃣ Gjenero JWT & refresh token
            var accessToken = _jwt.GenerateToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken();

            user.RefreshToken = TokenHasher.HashToken(refreshToken);
            user.RefreshTokenIp = ip;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            // 6️⃣ Vendos cookie të ndara për siguri
            if (httpContext != null)
            {
                // Access token skadon shpejt (30 min)
                httpContext.Response.Cookies.Append("access_token", accessToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddMinutes(30)
                });

                // Refresh token skadon më vonë (7 ditë)
                httpContext.Response.Cookies.Append("refresh_token", refreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });
            }

            return new AuthResult(true, "Company login successful", accessToken, refreshToken);

        }
    }
}
