using Application.Features.Commands.Command;
using Application.Features.Querys.Query;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRsmartAspireProject.ApiService.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobTypeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public JobTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Create([FromBody] AddTypeOfJobCommand command)
        {
            var result = await _mediator.Send(command);
            if( result == null) return BadRequest(result.Error); return Ok();
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetAll(CancellationToken token)
        {
            var query = new Application.Features.Querys.Query.GetAllJobTypesQuery();
            var result = await _mediator.Send(query, token);
            return result != null ? Ok(result) : NotFound();
        }
    }
}
