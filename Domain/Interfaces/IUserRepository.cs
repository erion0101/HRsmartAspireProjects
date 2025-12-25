using Domain.Entities;
using HRsmartAspireProject.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HRsmartAspireProject.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken);
        Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password);
        Task<IList<string>> GetUserRolesAsync(ApplicationUser user);
    }

}
