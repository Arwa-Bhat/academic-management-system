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
    public class SubjectController : ControllerBase
    {
        private readonly IMediator mediator;

        public SubjectController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet("[action]")]
        public async Task<ActionResult<AppResult<IEnumerable<SubjectDto>>>> GetAll()
        {
          var sub=  await mediator.Send(new GetAllSubjectQuery());
            return Ok(sub);
        
        }
        [HttpGet("[action]/{id}")]
        public async Task<ActionResult<AppResult<SubjectDto>>> GetById(Guid id)
        {
            var res = await mediator.Send(new GetSubjectByIdQuery(id));
            return Ok(res);
        }
        [HttpPost("[action]")]
        public async Task<ActionResult<AppResult<SubjectDto>>> Add(SubjectDto SubjectDto)
        {
            var res = await mediator.Send(new AddSubjectCommand(SubjectDto));
            return Ok(res);
        }
        [HttpPut("[action]")]
        public async Task<ActionResult<AppResult<SubjectDto>>> Update(SubjectDto SubjectDto)
        {
            var res = await mediator.Send(new UpdateSubjectCommand(SubjectDto));
            return Ok(res);
        }
        [HttpDelete("[action]/{id}")]
        public async Task<ActionResult<AppResult<SubjectDto>>> Delete(Guid id)
        {
            var res = await mediator.Send(new DeleteSubjectCommand(id));
            return Ok(res);
        }
    }
}
