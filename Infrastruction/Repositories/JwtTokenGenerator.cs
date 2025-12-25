using Domain.Entities;
using Domain.ValueObject;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastruction.Repositories
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly JwtOptions _options;
        private readonly IConfiguration _configuration;
        private readonly UserManager<ApplicationUser> _userManager; 

        public JwtTokenGenerator(IOptions<JwtOptions> options,IConfiguration configuration,UserManager<ApplicationUser> userManager)
        {
            _options = options.Value;
            _configuration = configuration;
            _userManager = userManager;
        }
        

        public async  Task<(string Token, DateTime ExpiresAt)> GenerateToken(ApplicationUser user)
        {
            _options.Secret = _configuration["JwtOptions:Secret"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
              //  new(ClaimTypes.Role, user.Role.ToString())
            };
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var expires = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return (tokenString, expires);
        }
    }
}
