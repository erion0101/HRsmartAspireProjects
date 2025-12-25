
using Domain.Entities;
using HRsmartAspireProject.Domain.Entities;

namespace HRsmartAspireProject.Domain.Interfaces
{
    public interface IJwtTokenGenerator
    {
        Task<(string Token, DateTime ExpiresAt)> GenerateToken(ApplicationUser user);
    }
}
