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
    public class DepartmentController : ControllerBase
    {
        private readonly IMediator mediator;

        public DepartmentController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<AppResult<IEnumerable<DepartmentDto>>>> GetAll()
        {
            var employees = await mediator.Send(new GetAllDepartmentQuery());
            return Ok(employees);
        }
        [HttpGet("[action]/{id}")]
        public async Task<ActionResult<AppResult<DepartmentDto>>> GetById(Guid id)
        {
            var res = await mediator.Send(new GetDepartmentByIdQuery(id));
            return Ok(res);
        }
        [HttpPost("[action]")]
        public async Task<ActionResult<AppResult<DepartmentDto>>> Add(DepartmentDto DepartmentDto)
        {
            var res = await mediator.Send(new AddDepartmentCommand(DepartmentDto));
            return Ok(res);
        }
        [HttpPut("[action]")]
        public async Task<ActionResult<AppResult<DepartmentDto>>> Update(DepartmentDto DepartmentDto)
        {
            var res = await mediator.Send(new UpdateDepartmentCommand(DepartmentDto));
            return Ok(res);
        }
        [HttpDelete("[action]/{id}")]
        public async Task<ActionResult<AppResult<DepartmentDto>>> Delete(Guid id)
        {
            var res = await mediator.Send(new DeleteDepartmentCommand(id));
            return Ok(res);
        }




    }

}
