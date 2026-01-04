using Application.DTOs;
using Application.Features.Commands.Command;
using Application.Services.IServices;
using Domain.Entities;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class RegisterCompanyHandler : IRequestHandler<RegisterCompanyCommand, AuthResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwt;

        public RegisterCompanyHandler(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ApplicationDbContext context,
        IJwtService jwt)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _jwt = jwt;
        }

        public async Task<AuthResult> Handle(RegisterCompanyCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
                return new AuthResult(false, "Email already exists", null, null);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                UserName = request.Email,
                AccountType = "Company",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResult(false, errors, null, null);
            }

            if (!await _roleManager.RoleExistsAsync("Company"))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>("Company"));
            }
            await _userManager.AddToRoleAsync(user, "Company");

            var company = new Company
            {
                CompanyName = request.CompanyName,
                CompanyWebURL = request.CompanyWebURL,
                CompanyAdress = request.CompanyAdress,
                CompanyPostCode = request.CompanyPostCode,
                OwnerUserId = user.Id,
                CompanyDescription = request.CompanyDescription
            };

            _context.Company.Add(company);
            await _context.SaveChangesAsync(cancellationToken);

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwt.GenerateToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return new AuthResult(true, "Company registration successful", accessToken, refreshToken);
        }
    }
}
