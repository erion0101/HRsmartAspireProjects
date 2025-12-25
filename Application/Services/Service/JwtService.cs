using Application.DTOs;
using Application.Extension;
using Application.Services.IServices;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Service
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtService(IConfiguration config,
              UserManager<ApplicationUser> userManager,
        IHttpContextAccessor httpContextAccessor)
        {
            _config = config;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public string GenerateToken(ApplicationUser user, IList<string> roles)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Name, user.Email ?? ""),
            new Claim("FirstName", user.FirstName ?? ""),
            new Claim("LastName", user.LastName ?? "")
        };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
        public async Task<AuthResult> RefreshTokenAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
                return new AuthResult(false, "No HttpContext", null, null);

            var refreshToken = httpContext.Request.Cookies["refresh_token"];
            if (string.IsNullOrEmpty(refreshToken))
                return new AuthResult(false, "No refresh token", null, null);

            // 1️⃣ Gjej user-at që kanë refresh token
            var users = await _userManager.Users
                .Where(u => u.RefreshToken != null)
                .ToListAsync();

            // 2️⃣ Verifiko hash-in
            var user = users.FirstOrDefault(u =>
                TokenHasher.VerifyToken(refreshToken, u.RefreshToken));

            if (user == null)
                return new AuthResult(false, "Invalid refresh token", null, null);

            if (user.RefreshTokenExpiry < DateTime.UtcNow)
                return new AuthResult(false, "Refresh token expired", null, null);

            var currentIp = httpContext.Connection.RemoteIpAddress?.ToString();
            if (user.RefreshTokenIp != currentIp)
                return new AuthResult(false, "IP mismatch", null, null);

            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = GenerateToken(user, roles);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = TokenHasher.HashToken(newRefreshToken);
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            user.RefreshTokenIp = currentIp;

            await _userManager.UpdateAsync(user);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            };

            httpContext.Response.Cookies.Append("access_token", newAccessToken, cookieOptions);
            httpContext.Response.Cookies.Append("refresh_token", newRefreshToken, cookieOptions);

            return new AuthResult(true, "Token refreshed", newAccessToken, newRefreshToken);
        }
    }
}
