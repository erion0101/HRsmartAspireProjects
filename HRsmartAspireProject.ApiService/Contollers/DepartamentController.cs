using Application.Features.Commands.Command;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRsmartAspireProject.ApiService.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> CreateDepartament(string departament, CancellationToken token)
        {
            var command = new CreateDepartamentCommand(departament);
            var result = await _mediator.Send(command, token);
            if (result.IsSuccess) return Ok(result);
            return BadRequest(result.Error);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetAll(CancellationToken token)
        {
            var query = new Application.Features.Querys.Query.GetAllDepartmentsQuery();
            var result = await _mediator.Send(query, token);
            return result != null ? Ok(result) : NotFound();
        }
    }
}
