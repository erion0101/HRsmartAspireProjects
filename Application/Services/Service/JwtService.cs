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

            // Get user ID from the access token (sent in Authorization header)
            var userIdClaim = httpContext.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                return new AuthResult(false, "Invalid or missing access token", null, null);

            // Find user by ID
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return new AuthResult(false, "User not found", null, null);

            // Get refresh token from database (not from cookies)
            if (string.IsNullOrEmpty(user.RefreshToken))
                return new AuthResult(false, "No refresh token found in database", null, null);

            // Verify refresh token is not expired
            if (user.RefreshTokenExpiry < DateTime.UtcNow)
                return new AuthResult(false, "Refresh token expired", null, null);

            // Verify IP binding (optional security check)
            var currentIp = httpContext.Connection.RemoteIpAddress?.ToString();
            if (!string.IsNullOrEmpty(user.RefreshTokenIp) && user.RefreshTokenIp != currentIp)
                return new AuthResult(false, "IP mismatch", null, null);

            // Generate new tokens
            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = GenerateToken(user, roles);
            var newRefreshToken = GenerateRefreshToken();

            // Update refresh token in database (not in cookies)
            user.RefreshToken = TokenHasher.HashToken(newRefreshToken);
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            user.RefreshTokenIp = currentIp;

            await _userManager.UpdateAsync(user);

            // Return new access token (client stores it in memory)
            // Refresh token stays in database, not returned to client
            return new AuthResult(true, "Token refreshed", newAccessToken, null);
        }
    }
}
