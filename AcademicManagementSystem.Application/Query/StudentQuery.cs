using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Query
{
    public record GetAllStudentQuery : IRequest<AppResult<IEnumerable<StudentDto>>> { }

    public record GetStudentByIdQuery(Guid id) : IRequest<AppResult<StudentDto>> { }

}
