using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Command
{
    public record AddSubjectCommand(SubjectDto dto) : IRequest<AppResult<SubjectDto>> { }
    public record UpdateSubjectCommand(SubjectDto dto) : IRequest<AppResult<SubjectDto>> { }
    public record DeleteSubjectCommand(Guid id) : IRequest<AppResult<SubjectDto>> { }

}
