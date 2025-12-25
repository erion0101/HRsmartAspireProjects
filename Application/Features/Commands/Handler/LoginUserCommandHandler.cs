using Application.DTOs;
using Application.Extension;
using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Application.Services.IServices;
using Domain.Entities;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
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

    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwt;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoginAttemptService _loginAttemptService;

        public LoginCommandHandler(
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


        public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var ip = httpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            // 1️⃣ Brute-force / Rate limiting
            if (_loginAttemptService.IsBlocked(ip))
                return new AuthResult(false, "Too many login attempts. Try again later.", null, null);

            // 2️⃣ Gjej user
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                _loginAttemptService.AddAttempt(ip);
                return new AuthResult(false, "User not found", null, null);
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
            {
                _loginAttemptService.AddAttempt(ip);
                return new AuthResult(false, "Invalid password", null, null);
            }

            _loginAttemptService.ResetAttempts(ip);

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwt.GenerateToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken();

            user.RefreshToken = TokenHasher.HashToken(refreshToken); // hash token
            user.RefreshTokenIp = ip;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7) // refresh token cookie
            };

            if (httpContext != null)
            {
                httpContext.Response.Cookies.Append("access_token", accessToken, cookieOptions);
                httpContext.Response.Cookies.Append("refresh_token", refreshToken, cookieOptions);
            }

            return new AuthResult(true, "Login successful", accessToken, refreshToken);
        }

    }
}
