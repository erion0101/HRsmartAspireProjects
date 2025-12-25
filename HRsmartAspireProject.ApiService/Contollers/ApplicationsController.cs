using Application.DTOs;
using Application.Features.Commands.Command;
using Application.Features.Querys.Query;
using HRsmartAspireProject.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HRsmartAspireProject.ApiService.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApplicationsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> HasUserApplied(Guid UserId,Guid JobId,CancellationToken token)
        {
            var query = new HasUserAppliedQuery(UserId, JobId);
            var result = await _mediator.Send(query, token);
            return Ok(result);
        }
        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Applys(JobApplicationCommand commands, CancellationToken token)
        {
            var result = await _mediator.Send(commands, token);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        //[HttpPost("jobs/{jobId:guid}/apply")]
        //[Authorize(Roles = "Candidate")]
        //public async Task<IActionResult> Apply(Guid jobId)
        //{
        //    var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        //    var cmd = new ApplyToJobCommand(jobId, userId);
        //    var result = await _mediator.Send(cmd);
        //    return Ok(result);
        //}

        [HttpGet("applications/job/{jobId:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IEnumerable<ApplicationDto>> GetForJob(Guid jobId)
            => await _mediator.Send(new GetCandidatesForJobQuery(jobId));

        [HttpGet("applications/candidate/{userId:guid}")]
        [Authorize]
        public async Task<IEnumerable<ApplicationDto>> GetForCandidate(Guid userId)
            => await _mediator.Send(new GetApplicationsForCandidateQuery(userId));
    }

}
