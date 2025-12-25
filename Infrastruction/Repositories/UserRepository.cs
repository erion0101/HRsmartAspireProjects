using Domain.Entities;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
using Infrastruction.dbContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastruction.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public UserRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _context = context;
        }
        public async Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password)
        {
            return await _userManager.CreateAsync(user, password);
        }

        public async Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<IList<string>> GetUserRolesAsync(ApplicationUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }

        //public async Task AddAsync(ApplicationUser user, CancellationToken cancellationToken = default) =>
        //    await _context.Users.AddAsync(user, cancellationToken);

        //public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        //    await _context.Users.AnyAsync(u => u.Email == email, cancellationToken);
        //public Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        //    _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);


        //public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        //    _context.Users.AnyAsync(u => u.Email == email, cancellationToken);

        //public Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        //    _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        //public async Task AddAsync(ApplicationUser user, CancellationToken cancellationToken = default)=>
        //    await _context.Users.AddAsync(user, cancellationToken);

    }

}
