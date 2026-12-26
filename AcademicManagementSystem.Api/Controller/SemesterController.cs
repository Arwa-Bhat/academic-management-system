using AcademicManagementSystem.Application.Command;
using AcademicManagementSystem.Application.Query;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AcademicManagementSystem.Api.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class SemesterController : ControllerBase
    {
        private readonly IMediator mediator;

        public SemesterController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet("[action]")]
        public async Task<ActionResult<AppResult<IEnumerable<SemesterDto>>>> GetAll()
        {
            var employees = await mediator.Send(new GetAllSemesterQuery());
            return Ok(employees);
        }
        [HttpGet("[action]/{id}")]
        public async Task<ActionResult<AppResult<SemesterDto>>> GetById(Guid id)
        {
            var res = await mediator.Send(new GetSemesterByIdQuery(id));
            return Ok(res);
        }
        [HttpPost("[action]")]
        public async Task<ActionResult<AppResult<SemesterDto>>> Add(SemesterDto SemesterDto)
        {
            var res = await mediator.Send(new AddSemesterCommand(SemesterDto));
            return Ok(res);
        }
        [HttpPut("[action]")]
        public async Task<ActionResult<AppResult<SemesterDto>>> Update(SemesterDto SemesterDto)
        {
            var res = await mediator.Send(new UpdateSemesterCommand(SemesterDto));
            return Ok(res);
        }
        [HttpDelete("[action]/{id}")]
        public async Task<ActionResult<AppResult<SemesterDto>>> Delete(Guid id)
        {
            var res = await mediator.Send(new DeleteSemesterCommand(id));
            return Ok(res);
        }
    }
}
