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
    public class SemesterCommandHandler(ISemesterRepository semesterRepository) : IRequestHandler<AddSemesterCommand, AppResult<SemesterDto>>,
        IRequestHandler<UpdateSemesterCommand, AppResult<SemesterDto>>,
        IRequestHandler<DeleteSemesterCommand, AppResult<SemesterDto>>
    {
        private readonly ISemesterRepository semesterRepository = semesterRepository;

        public async Task<AppResult<SemesterDto>> Handle(AddSemesterCommand request, CancellationToken cancellationToken)
        {
            Semester sem = new Semester
            {
                Id = Guid.CreateVersion7(),
                SemesterName=request.dto.SemesterName,
                SemesterNumber=request.dto.SemesterNumber,
                CourseId=request.dto.CourseId,
            };

            await semesterRepository.AddAsync(sem);
            var res = await semesterRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<SemesterDto>.Success(SemesterDto.Todto(sem),"Semester Added Successfully");
            }
            else
            {
                return AppResult<SemesterDto>.Failure("Something went wrong");
            }
        }

        public async Task<AppResult<SemesterDto>> Handle(UpdateSemesterCommand request, CancellationToken cancellationToken)
        {
            var sem = await semesterRepository.GetById(request.dto.Id);
            sem.SemesterName= request.dto.SemesterName;
            sem.SemesterNumber= request.dto.SemesterNumber;
            sem.CourseId= request.dto.CourseId;
            await semesterRepository.UpdateAsync(sem);
            var res=await semesterRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<SemesterDto>.Success(SemesterDto.Todto(sem), "Semester Updated Successfully");
            }
            else
            {
                return AppResult<SemesterDto>.Failure("Something went wrong");
            }

        }

        public async Task<AppResult<SemesterDto>> Handle(DeleteSemesterCommand request, CancellationToken cancellationToken)
        {
            var sem = await semesterRepository.GetById(request.id);
            await semesterRepository.DeleteAsync(sem);
            var res = await semesterRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<SemesterDto>.Success(SemesterDto.Todto(sem), "Semester Deleted");
            }
            else
            {
                return AppResult<SemesterDto>.Failure("Something went wrong");
            }
        }
    }
}
