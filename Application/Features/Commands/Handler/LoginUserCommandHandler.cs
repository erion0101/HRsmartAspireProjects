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
using Microsoft.EntityFrameworkCore;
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
            var httpContext = _httpContextAccessor.HttpContext!;
            var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var userAgent = httpContext.Request.Headers["User-Agent"].ToString() ?? "unknown";

            var email = request.Email.Trim().ToLower();
            var attemptKey = $"{ip}:{email}";

            if (_loginAttemptService.IsBlocked(attemptKey))
                return new AuthResult(false, "Invalid credentials", null, null);

            var normalizedEmail = _userManager.NormalizeEmail(email);
            if(normalizedEmail == null)
                return new AuthResult(false, "Invalid credentials", null, null);
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);


            if (user == null || !user.EmailConfirmed)
            {
                _loginAttemptService.AddAttempt(attemptKey);
                return new AuthResult(false, "Invalid credentials", null, null);
            }

            if (!await _userManager.IsInRoleAsync(user, "User"))
            {
                _loginAttemptService.AddAttempt(attemptKey);
                return new AuthResult(false, "Invalid credentials", null, null);
            }

            if (!await _userManager.CheckPasswordAsync(user, request.Password))
            {
                _loginAttemptService.AddAttempt(attemptKey);
                return new AuthResult(false, "Invalid credentials", null, null);
            }

            _loginAttemptService.ResetAttempts(attemptKey);

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwt.GenerateToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken();

            user.RefreshToken = TokenHasher.HashToken(refreshToken);
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            user.RefreshTokenIp = ip;
            user.RefreshTokenUserAgent = userAgent;

            await _userManager.UpdateAsync(user);

            // Refresh token ruhet në database, jo në cookie
            // Në Blazor Server, cookies nuk funksionojnë siç duhet për server-side requests
            // Access token ruhet në memory server-side

            return new AuthResult(true, "Login successful", accessToken, null);
        }

    }
}