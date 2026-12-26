using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Command
{
    public record AddSemesterCommand(SemesterDto dto) : IRequest<AppResult<SemesterDto>> { }
    public record UpdateSemesterCommand(SemesterDto dto) : IRequest<AppResult<SemesterDto>> { }
    public record DeleteSemesterCommand(Guid id) : IRequest<AppResult<SemesterDto>> { }
   
}
