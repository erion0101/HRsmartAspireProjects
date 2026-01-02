using Application.DTOs;
using Application.Features.Commands.Command;
using Application.Features.Querys.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRsmartAspireProject.ApiService.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AiController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("recommend-jobs/{candidateId:guid}")]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> GenerateRecommendations(Guid candidateId)
        {
            var result = await _mediator.Send(new GenerateRecommendedJobsCommand(candidateId));
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpGet("recommended-jobs/{candidateId:guid}")]
        [Authorize(Roles = "Candidate")]
        public async Task<IEnumerable<RecommendedJobDto>> GetRecommendations(Guid candidateId)
            => await _mediator.Send(new GetRecommendedJobsQuery(candidateId));
    }
}
