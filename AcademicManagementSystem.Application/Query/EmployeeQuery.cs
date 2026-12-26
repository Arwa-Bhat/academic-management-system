using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Query
{
    public record GetAllEmployeeQuery: IRequest<AppResult<IEnumerable<EmployeeDto>>> { }
    public record GetEmployeeByIdQuery(Guid id) : IRequest<AppResult<EmployeeDto>> { }
   
}