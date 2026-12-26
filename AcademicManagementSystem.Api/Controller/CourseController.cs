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
    public class CourseController : ControllerBase
    {
        private readonly IMediator mediator;

        public CourseController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet("[action]")]
        public async Task<ActionResult<AppResult<IEnumerable<CourseDto>>>> GetAll()
        {
            var employees = await mediator.Send(new GetAllCourseQuery());
            return Ok(employees);
        }
        [HttpGet("[action]/{id}")]
        public async Task<ActionResult<AppResult<CourseDto>>> GetById(Guid id)
        {
            var res = await mediator.Send(new GetCourseByQuery(id));
            return Ok(res);
        }
        [HttpPost("[action]")]
        public async Task<ActionResult<AppResult<CourseDto>>> Add(CourseDto CourseDto)
        {
            var res = await mediator.Send(new AddCourseCommand(CourseDto));
            return Ok(res);
        }
        [HttpPut("[action]")]
        public async Task<ActionResult<AppResult<CourseDto>>> Update(CourseDto CourseDto)
        {
            var res = await mediator.Send(new UpdateCourseCommand(CourseDto));
            return Ok(res);
        }
        [HttpDelete("[action]/{id}")]
        public async Task<ActionResult<AppResult<CourseDto>>> Delete(Guid id)
        {
            var res = await mediator.Send(new DeleteCourseCommand(id));
            return Ok(res);
        }

    }
}
