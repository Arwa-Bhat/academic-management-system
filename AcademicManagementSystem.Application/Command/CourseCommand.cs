using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Command
{
    public record AddCourseCommand(CourseDto dto) : IRequest<AppResult<CourseDto>> { }
    public record UpdateCourseCommand(CourseDto dto): IRequest<AppResult<CourseDto>> { }
    public record DeleteCourseCommand(Guid id) : IRequest<AppResult<CourseDto>> { }

}
