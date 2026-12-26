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
    public class StudentController : ControllerBase
    {
        private readonly IMediator mediator;

        public StudentController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet("[action]")]
        public async Task<ActionResult<AppResult<IEnumerable<StudentDto>>>> GetAll()
        {
            var employees = await mediator.Send(new GetAllStudentQuery());
            return Ok(employees);
        }
        [HttpGet("[action]/{id}")]
        public async Task<ActionResult<AppResult<StudentDto>>> GetById(Guid id)
        {
            var res = await mediator.Send(new GetStudentByIdQuery(id));
            return Ok(res);
        }
        [HttpPost("[action]")]
        public async Task<ActionResult<AppResult<StudentDto>>> Add(StudentDto StudentDto)
        {
            var res = await mediator.Send(new AddStudentCommand(StudentDto));
            return Ok(res);
        }
        [HttpPut("[action]")]
        public async Task<ActionResult<AppResult<StudentDto>>> Update(StudentDto StudentDto)
        {
            var res = await mediator.Send(new UpdateStudentCommand(StudentDto));
            return Ok(res);
        }
        [HttpDelete("[action]/{id}")]
        public async Task<ActionResult<AppResult<StudentDto>>> Delete(Guid id)
        {
            var res = await mediator.Send(new DeleteStudentCommand(id));
            return Ok(res);
        }
    }
}
