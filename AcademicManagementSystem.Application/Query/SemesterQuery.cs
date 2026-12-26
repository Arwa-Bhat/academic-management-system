using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Query
{
    public record GetAllSemesterQuery : IRequest<AppResult<IEnumerable<SemesterDto>>> { }
    public record GetSemesterByIdQuery (Guid id): IRequest<AppResult<SemesterDto>> { }
  
}
