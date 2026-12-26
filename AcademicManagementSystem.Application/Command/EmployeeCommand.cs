using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Command
{
    public  record AddEmployeeCommand(EmployeeDto employee):IRequest<AppResult<EmployeeDto>> { }
    public record UpdateEmployeeCommand(EmployeeDto employee) :IRequest<AppResult<EmployeeDto>> { }
    public record DeleteEmployeeCommand(Guid id) : IRequest<AppResult<EmployeeDto>>{ }

}
