using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Query
{
    public record GetAllSubjectQuery : IRequest<AppResult<IEnumerable<SubjectDto>>> { }
    public record GetSubjectByIdQuery (Guid id): IRequest<AppResult<SubjectDto>> { }
  
}
