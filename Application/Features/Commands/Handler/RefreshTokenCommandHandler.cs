using Application.DTOs;
using Application.Extension;
using Application.Services.IServices;
using Application.Services.Service;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwtService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _env;


        public RefreshTokenCommandHandler(
       UserManager<ApplicationUser> userManager,
       IJwtService jwtService,
       IHttpContextAccessor httpContextAccessor,
       IWebHostEnvironment env)
        {
            _userManager = userManager;
            _jwtService = jwtService;
            _httpContextAccessor = httpContextAccessor;
            _env = env;
        }


        public async Task<AuthResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
                return new AuthResult(false, "No HttpContext", null, null);

            var refreshToken = httpContext.Request.Cookies["refresh_token"];
            if (string.IsNullOrEmpty(refreshToken))
                return new AuthResult(false, "No refresh token", null, null);

            var hashedToken = TokenHasher.HashToken(refreshToken);

            var user = await _userManager.Users
                .SingleOrDefaultAsync(u => u.RefreshToken == hashedToken, cancellationToken);

            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
                return new AuthResult(false, "Invalid or expired refresh token", null, null);

            var currentIp = httpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString();
            var skipIpCheck = _env.IsDevelopment() || _env.IsEnvironment("Local");

            if (!skipIpCheck && user.RefreshTokenIp != currentIp)
                return new AuthResult(false, "IP mismatch", null, null);

            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = _jwtService.GenerateToken(user, roles);

            var newRefreshToken = _jwtService.GenerateRefreshToken();
            user.RefreshToken = TokenHasher.HashToken(newRefreshToken);
            user.RefreshTokenIp = currentIp;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            await _userManager.UpdateAsync(user);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = !_env.IsDevelopment(),
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            };

            httpContext.Response.Cookies.Append("access_token", newAccessToken, cookieOptions);
            httpContext.Response.Cookies.Append("refresh_token", newRefreshToken, cookieOptions);

            return new AuthResult(true, "Token refreshed", newAccessToken, newRefreshToken);
            //var httpContext = _httpContextAccessor.HttpContext;
            //if (httpContext == null)
            //    return new AuthResult(false, "No HttpContext", null, null);

            //var refreshToken = httpContext.Request.Cookies["refresh_token"];
            //if (string.IsNullOrEmpty(refreshToken))
            //    return new AuthResult(false, "No refresh token", null, null);

            //var hashedToken = TokenHasher.HashToken(refreshToken);

            //// Gjej user sipas hashed token
            //var user = await _userManager.Users
            //    .SingleOrDefaultAsync(u => u.RefreshToken == hashedToken, cancellationToken);

            //if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            //    return new AuthResult(false, "Invalid or expired refresh token", null, null);

            //// Kontroll IP (skip localhost)
            //var currentIp = httpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString();
            //var skipIpCheck = _env.IsDevelopment() || _env.IsEnvironment("Local");
            //if (!skipIpCheck && user.RefreshTokenIp != currentIp)
            //    return new AuthResult(false, "IP mismatch", null, null);

            //// Gjenero access token të ri
            //var roles = await _userManager.GetRolesAsync(user);
            //var newAccessToken = _jwtService.GenerateToken(user, roles);

            //// Gjenero refresh token të ri
            //var newRefreshToken = _jwtService.GenerateRefreshToken();
            //user.RefreshToken = TokenHasher.HashToken(newRefreshToken);
            //user.RefreshTokenIp = currentIp;
            //user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            //await _userManager.UpdateAsync(user);

            //// Update cookies
            //var cookieOptions = new CookieOptions
            //{
            //    HttpOnly = true,
            //    Secure = !_env.IsDevelopment(),
            //    SameSite = SameSiteMode.Strict,
            //    Expires = DateTimeOffset.UtcNow.AddDays(7)
            //};

            //httpContext.Response.Cookies.Append("access_token", newAccessToken, cookieOptions);
            //httpContext.Response.Cookies.Append("refresh_token", newRefreshToken, cookieOptions);

            //return new AuthResult(true, "Token refreshed", newAccessToken, newRefreshToken);
        }
    }
}
