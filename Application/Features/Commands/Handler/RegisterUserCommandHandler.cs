using Application.DTOs;
using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Application.Services.IServices;
using Domain.Entities;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Enum;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResult>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwt;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public RegisterCommandHandler(
            UserManager<ApplicationUser> userManager,
            IJwtService jwt,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _userManager = userManager;
            _jwt = jwt;
            _roleManager = roleManager;
        }
        public async Task<AuthResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
                return new AuthResult(false, "Email already exists", null, null);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                UserName = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                AccountType = "User",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };
            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResult(false, errors, null, null);
            }


            if (!await _roleManager.RoleExistsAsync("User"))
            {
                var role = new IdentityRole<Guid>("User")
                {
                    ConcurrencyStamp = Guid.NewGuid().ToString() // inicializon ConcurrencyStamp
                };
                await _roleManager.CreateAsync(role);
            }

            //if (!await _roleManager.RoleExistsAsync("User"))
            //    await _roleManager.CreateAsync(new IdentityRole<Guid>("User"));

            await _userManager.AddToRoleAsync(user, "User");

            // Gjeneroj JWT dhe Refresh Token
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwt.GenerateToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken();

            // Ruaj Refresh Token ne DB ose në user entity
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return new AuthResult(true, "Registration successful", accessToken, refreshToken);
        }
    }
    

}
