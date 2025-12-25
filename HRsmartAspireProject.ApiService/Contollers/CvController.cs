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
        //[Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Upload([FromForm]UploadCVCommand cmd)
        {
            if (cmd.CvFile is null || cmd.CvFile.Length == 0)
                return BadRequest("Invalid file.");

            var result = await _mediator.Send(cmd);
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

            // Kthe file për shkarkim
            return File(cv.CvFile, contentType, cv.FileName);
        }
    }
}
