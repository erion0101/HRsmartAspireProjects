using Application.DTOs;
using Application.Features.Commands.Command;
using Application.Features.Querys.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRsmartAspireProject.ApiService.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public JobsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetJobById(Guid id, CancellationToken token)
        {
            var query = new GetJobByIdQuery(id);
            var result = await _mediator.Send(query, token);
            return result is not null ? Ok(result) : NotFound();
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetAllJobs(CancellationToken token)
        {
            var query = new GetAllJobsQuery();
            var result = await _mediator.Send(query, token);
            return result is not null ? Ok(result) : NotFound();
        }

        [HttpGet]
        [Route("[action]")]
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> GetJobsWithApplicants(CancellationToken token)
        {
            var query = new Application.Features.Querys.Query.GetJobsWithApplicantsQuery();
            var result = await _mediator.Send(query, token);
            return result is not null ? Ok(result) : NotFound();
        }


        

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Create([FromBody]AddJobCommand command)
        {
            var result = await _mediator.Send(command);

            return result.IsSuccess
                ? CreatedAtAction(nameof(GetByTestId), new { id = result.Value }, result.Value)
                : BadRequest(result.Error);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<JobDetailDto>> GetByTestId(Guid id)
        {
            var job = await _mediator.Send(new GetJobByIdQuery(id));
            return job is null ? NotFound() : Ok(job);
        }
    }
}
