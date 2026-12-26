using AcademicManagementSystem.Application.Command;
using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Handler
{
    public class SubjectCommandHandler(ISubjectRepository subjectRepository) : IRequestHandler<AddSubjectCommand, AppResult<SubjectDto>>,
        IRequestHandler<UpdateSubjectCommand, AppResult<SubjectDto>>,
        IRequestHandler<DeleteSubjectCommand, AppResult<SubjectDto>>

    {
        private readonly ISubjectRepository subjectRepository = subjectRepository;

        public async Task<AppResult<SubjectDto>> Handle(AddSubjectCommand request, CancellationToken cancellationToken)
        {
            var subject = new Subject
            {
                Id=Guid.CreateVersion7(),
                SubjectName=request.dto.SubjectName,
                SubjectCode=request.dto.SubjectCode,
                SubjectCredits=request.dto.SubjectCredits,
                TotalMarks=request.dto.TotalMarks,
                PassingMarks=request.dto.PassingMarks,
                SemesterId=request.dto.SemesterId
            };
            await subjectRepository.AddAsync(subject);
            var res = await subjectRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<SubjectDto>.Success(SubjectDto.ToDto(subject), "Subject Added successfully");
            }
            else
            {
                return AppResult<SubjectDto>.Failure("Something went wrong");
            }
        }

        public async Task<AppResult<SubjectDto>> Handle(UpdateSubjectCommand request, CancellationToken cancellationToken)
        {
            var subject = await subjectRepository.GetById(request.dto.Id);
            subject.SubjectName= request.dto.SubjectName;
            subject.SubjectCode= request.dto.SubjectCode;
            subject.SubjectCredits= request.dto.SubjectCredits;
            subject.TotalMarks= request.dto.TotalMarks;
            subject.PassingMarks= request.dto.PassingMarks;
            subject.SemesterId = request.dto.SemesterId;
            await subjectRepository.UpdateAsync(subject);
            var res=await subjectRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<SubjectDto>.Success(SubjectDto.ToDto(subject), "Subject Updated");
            }
            else
            {
                return AppResult<SubjectDto>.Failure("Something went Wrong");
            }
        }

        public async Task<AppResult<SubjectDto>> Handle(DeleteSubjectCommand request, CancellationToken cancellationToken)
        {
            var subject = await subjectRepository.GetById(request.id);
            if(subject is null)
            {
                return AppResult<SubjectDto>.Failure("No subject with this id founded");
            }
            await subjectRepository.DeleteAsync(subject);
            var res = await subjectRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<SubjectDto>.Success(SubjectDto.ToDto(subject), "Subject deleted");
            }
            return AppResult<SubjectDto>.Failure("Something went wrong");
        }
    }
}
