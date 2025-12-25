using Application.Features.Commands.Command;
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
    }
}
