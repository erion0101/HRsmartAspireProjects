using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRsmartAspireProject.ApiService.Contollers;

/// <summary>
/// Controller for managing job match results.
/// </summary>
[Route("api/[controller]")]
[ApiController]
//[Authorize]
public sealed class JobMatchResultController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<JobMatchResultController> _logger;

    public JobMatchResultController(IMediator mediator, ILogger<JobMatchResultController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Add a new job match result for an application.
    /// </summary>
    /// <param name="command">Job match result command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created match result ID</returns>
    /// <response code="201">Match result created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="401">Unauthorized</response>
    [HttpPost]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddJobMatchResult(
        [FromBody] AddResultOfJobCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsSuccess)
            {
                return CreatedAtAction(
                    nameof(AddJobMatchResult),
                    new { id = result.Value },
                    result);
            }

            _logger.LogWarning("Failed to add job match result: {Error}", result.Error);
            return BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding job match result for ApplicationId: {ApplicationId}", command.ApplicationId);
            return StatusCode(500, new { error = "An error occurred while processing the request." });
        }
    }
}

