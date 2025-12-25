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

        [HttpPost("analyze/{applicationId:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Analyze(Guid applicationId)
        {
            var result = await _mediator.Send(new AnalyzeCVCommand(applicationId));
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpGet("result/{applicationId:guid}")]
        [Authorize]
        public async Task<ActionResult<AIScoreDto>> GetResult(Guid applicationId)
        {
            var score = await _mediator.Send(new GetAIScoreQuery(applicationId));
            return score is null ? NotFound() : Ok(score);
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
