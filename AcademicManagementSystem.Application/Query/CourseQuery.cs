using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Query
{
    public record GetAllCourseQuery : IRequest<AppResult<IEnumerable<CourseDto>>> { }
    public record GetCourseByQuery (Guid id): IRequest<AppResult<CourseDto>> { }
  
}
