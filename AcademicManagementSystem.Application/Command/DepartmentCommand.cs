using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Command
{
    public record AddDepartmentCommand(DepartmentDto dto):IRequest<AppResult<DepartmentDto>> { }
    public record UpdateDepartmentCommand(DepartmentDto dto):IRequest<AppResult<DepartmentDto>> { }    
    public record DeleteDepartmentCommand(Guid id):IRequest<AppResult<DepartmentDto>> { }    

}
