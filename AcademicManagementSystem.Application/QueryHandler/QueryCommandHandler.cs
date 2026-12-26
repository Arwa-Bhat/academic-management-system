using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Application.Query;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.QueryHandler
{
    public class QueryCommandHandler(ISemesterRepository semesterRepository) : IRequestHandler<GetAllSemesterQuery, AppResult<IEnumerable<SemesterDto>>>,
         IRequestHandler<GetSemesterByIdQuery, AppResult<SemesterDto>>
    {
        public async Task<AppResult<IEnumerable<SemesterDto>>> Handle(GetAllSemesterQuery request, CancellationToken cancellationToken)
        {
            var sem = await semesterRepository.GetAllAsync();
            var res = sem.Select(x => new SemesterDto
            {
                Id=x.Id,
                SemesterName    =x.SemesterName,
                SemesterNumber =x.SemesterNumber,
                CourseId =x.CourseId,
            }).ToList();
            return AppResult<IEnumerable<SemesterDto>>.Success(res);
        }

        public async Task<AppResult<SemesterDto>> Handle(GetSemesterByIdQuery request, CancellationToken cancellationToken)
        {
            var res = await semesterRepository.GetById(request.id);
            SemesterDto sem = new SemesterDto
            {
                Id=res.Id,
                SemesterName=res.SemesterName,
                SemesterNumber=res.SemesterNumber,
                CourseId=res.CourseId,  
            };
            return AppResult<SemesterDto>.Success(sem);
        }
    }
}
