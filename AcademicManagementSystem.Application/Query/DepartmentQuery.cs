using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Query
{
    public record GetAllDepartmentQuery : IRequest<AppResult<IEnumerable<DepartmentDto>>> { }
    public record GetDepartmentByIdQuery(Guid id) : IRequest<AppResult<DepartmentDto>> { }
 
}
