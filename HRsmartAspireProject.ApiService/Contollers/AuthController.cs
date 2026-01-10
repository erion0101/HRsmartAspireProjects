using Application.DTOs;
using Application.Features.Commands;
using Application.Features.Commands.Command;
using Application.Features.Querys.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRsmartAspireProject.ApiService.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [Route("[action]")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var query = new GetCurrentUserQuery();
            var userInfo = await _mediator.Send(query);
            if (userInfo == null) return Unauthorized(); else return Ok(userInfo);
        }
        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> RegisterCompany(RegisterCompanyCommand dto)
        {
            var command = new RegisterCompanyCommand
                (dto.Email, dto.Password, dto.CompanyName, 
                dto.CompanyWebURL, dto.CompanyAdress, dto.CompanyPostCode,dto.CompanyDescription);
            var result = await _mediator.Send(command);
            if (!result.Success) return BadRequest(result.Message);

            return Ok(result);
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {

            var command = new RegisterCommand(dto.FirstName, dto.LastName, dto.Email, dto.Password);
            var result = await _mediator.Send(command);
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPost]
        [Route("[action]")]

        public async Task<IActionResult> LoginCompany(LoginCompanyCommand command)
        {
            var commands = new LoginCompanyCommand(command.Email, command.Password);
            var result = await _mediator.Send(commands);
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Login(LoginCommand dto)
        {
            var result = await _mediator.Send(new LoginCommand(dto.Email, dto.Password));
            if (!result.Success) return BadRequest(result.Message);

            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Logout()
        {
            var command = new LogoutCommand();
            var result = await _mediator.Send(command);
            if (!result.Success)return BadRequest(result); 
            return Ok(result);
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> RefreshToken()
        {
            var command =  new RefreshTokenCommand();
            var result = await _mediator.Send(command);
            if (!result.Success) return Unauthorized(result);  return Ok(result);
        }

        [HttpGet]
        [Route("[action]")]
        [Authorize]
        public async Task<IActionResult> GetMyCompany()
        {
            var query = new GetCompanyByUserIdQuery();
            var companyInfo = await _mediator.Send(query);
            if (companyInfo == null) return NotFound("Company not found for this user");
            return Ok(companyInfo);
        }

        [HttpGet]
        [Route("[action]")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetProfile()
        {
            var query = new GetUserProfileQuery();
            var profile = await _mediator.Send(query);
            if (profile == null) return NotFound("Profile not found");
            return Ok(profile);
        }

        [HttpGet]
        [Route("[action]")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetMyApplications()
        {
            var query = new GetUserApplicationsQuery();
            var applications = await _mediator.Send(query);
            return Ok(applications);
        }

        [HttpPut]
        [Route("[action]")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            var command = new Application.Features.Commands.Command.UpdateUserProfileCommand(
                request.PhoneNumber, 
                request.LinkedIn);
            var result = await _mediator.Send(command);
            if (result)
                return Ok(new { Success = true, Message = "Profile updated successfully" });
            return BadRequest(new { Success = false, Message = "Failed to update profile" });
        }
    }

    public class UpdateProfileRequest
    {
        public string? PhoneNumber { get; set; }
        public string? LinkedIn { get; set; }
    }
}