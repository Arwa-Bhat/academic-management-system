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
    public class SubjectQueryHandler(ISubjectRepository subjectRepository) : IRequestHandler<GetAllSubjectQuery, AppResult<IEnumerable<SubjectDto>>>,
        IRequestHandler<GetSubjectByIdQuery, AppResult<SubjectDto>>
      
    {
        private readonly ISubjectRepository subjectRepository = subjectRepository;


        public async Task<AppResult<IEnumerable<SubjectDto>>> Handle(GetAllSubjectQuery request, CancellationToken cancellationToken)
        {
            var subject = await subjectRepository.GetAllAsync();
            var res = subject.Select(x => new SubjectDto
            {
                Id = x.Id,
                SubjectName = x.SubjectName,
                SubjectCode = x.SubjectCode,
                SubjectCredits = x.SubjectCredits,
                TotalMarks = x.TotalMarks,
                PassingMarks = x.PassingMarks,
                SemesterId  = x.SemesterId,
            }).ToList();
            return AppResult<IEnumerable<SubjectDto>>.Success(res);
        }

        public async Task<AppResult<SubjectDto>> Handle(GetSubjectByIdQuery request, CancellationToken cancellationToken)
        {
            var subject = await subjectRepository.GetById(request.id);
            if(subject is null)
            {
                return AppResult<SubjectDto>.Failure("No subject found with this id");
            }
            SubjectDto res = new SubjectDto
            {
                Id= subject.Id,
                SubjectName =subject.SubjectName,
                SubjectCredits=subject.SubjectCredits,
                SubjectCode =subject.SubjectCode,
                PassingMarks=subject.PassingMarks,
                TotalMarks=subject.TotalMarks,  
                SemesterId = subject.SemesterId
            };
            return AppResult<SubjectDto>.Success(res);
        }
    }
}
