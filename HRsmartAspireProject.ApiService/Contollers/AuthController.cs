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
                dto.CompanyWebURL, dto.CompanyAdress, dto.CompanyPostCode);
            var result = await _mediator.Send(command);
            if (!result.Success) return BadRequest(result.Message);

            return Ok(result);
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _mediator.Send(new RegisterCommand(dto.Email, dto.Password, dto.FirstName, dto.LastName));
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPost]
        [Route("[action]")]

        public async Task<IActionResult> LoginCompany(LoginCompanyCommand command)
        {
            var result = await _mediator.Send(new LoginCommand(command.Email, command.Password));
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
            if (!result.Success)return BadRequest(result); return Ok(result);
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> RefreshToken()
        {
            var command =  new RefreshTokenCommand();
            var result = await _mediator.Send(command);
            if (!result.Success) return Unauthorized(result);  return Ok(result);
        }

    }
}
