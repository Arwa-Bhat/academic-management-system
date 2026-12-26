using AcademicManagementSystem.Application.Command;
using AcademicManagementSystem.Application.Query;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LHEcommerceBusinessHub.Api.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator mediator;

        public EmployeeController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet("[action]")]
        public async Task<ActionResult<AppResult<IEnumerable<EmployeeDto>>>> GetAll()
        {
            var employees = await mediator.Send(new GetAllEmployeeQuery());
            return Ok(employees);
        }
        [HttpGet("[action]/{id}")]
        public async Task<ActionResult<AppResult<EmployeeDto>>> GetById(Guid id)
        {
            var res = await mediator.Send(new GetEmployeeByIdQuery(id));
            return Ok(res);
        }
        [HttpPost("[action]")]
        public async Task<ActionResult<AppResult<EmployeeDto>>> Add(EmployeeDto employeeDto)
        {
            var res = await mediator.Send(new AddEmployeeCommand(employeeDto));
            return Ok(res);
        }
        [HttpPut("[action]")]
        public async Task<ActionResult<AppResult<EmployeeDto>>> Update(EmployeeDto employeeDto)
        {
            var res = await mediator.Send(new UpdateEmployeeCommand(employeeDto));
            return Ok(res);
        }
        [HttpDelete("[action]/{id}")]
        public async Task<ActionResult<AppResult<EmployeeDto>>> Delete(Guid id)
        {
            var res = await mediator.Send(new DeleteEmployeeCommand(id));
            return Ok(res);
        }
    }
}
