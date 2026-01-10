using Application.Features.Commands.Command;
using Application.Features.Querys.Query;
using Domain.Entities;
using HRsmartAspireProject.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HRsmartAspireProject.ApiService.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CvController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CvController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("upload")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Upload([FromForm]UploadCVCommand cmd)
        {
            if (cmd.CvFile is null || cmd.CvFile.Length == 0)
                return BadRequest("Invalid file.");

            // Get UserId from claims (logged in user)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
                return Unauthorized("User not authenticated.");

            // Override UserID with the logged in user's ID
            var command = new UploadCVCommand(
                cmd.FileName,
                cmd.FileType,
                userGuid, // Use logged in user's ID
                DateTime.UtcNow,
                cmd.CvFile
            );

            var result = await _mediator.Send(command);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpGet("{userId:guid}")]
        //[Authorize]
        public async Task<IActionResult> Get(Guid userId)
        {
            var query = new GetCVQuery(userId);
            var cv = await _mediator.Send(query);

            if (cv == null)
                return NotFound();

            // Krijo content type sipas tipit të file
            var contentType = cv.FileType switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".doc" => "application/msword",
                ".txt" => "text/plain",
                _ => "application/octet-stream"
            };

            // Kthe file për shkarkim me Content-Disposition header për emrin e file-it
            return File(cv.CvFile, contentType, cv.FileName);
        }
    }
}
