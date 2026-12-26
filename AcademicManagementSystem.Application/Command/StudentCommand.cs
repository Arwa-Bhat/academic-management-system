using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Command
{
    public record AddStudentCommand(StudentDto dto) : IRequest<AppResult<StudentDto>> { }
    public record UpdateStudentCommand(StudentDto dto) : IRequest<AppResult<StudentDto>> { }
    public record DeleteStudentCommand(Guid id) : IRequest<AppResult<StudentDto>> { }
  
}
