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
    public class StudentQueryHandler(IStudentRepository studentRepository) : IRequestHandler<GetAllStudentQuery, AppResult<IEnumerable<StudentDto>>>,
        IRequestHandler<GetStudentByIdQuery, AppResult<StudentDto>>

    {
        private readonly IStudentRepository studentRepository = studentRepository;

        public async Task<AppResult<IEnumerable<StudentDto>>> Handle(GetAllStudentQuery request, CancellationToken cancellationToken)
        {
            var student = await studentRepository.GetAllAsync();
            var res = student.Select(x => new StudentDto
            {
                Id = x.Id,
                Name= x.Name,
                Gender= x.Gender,
                DOB= x.DOB,
                JoiningDate= x.JoiningDate,
                CreatedBy= x.CreatedBy,

            }).ToList();
            return AppResult<IEnumerable<StudentDto>>.Success(res);
        }

        public async Task<AppResult<StudentDto>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var student = await studentRepository.GetById(request.id);
            StudentDto res = new StudentDto
            {
                Id=student.Id,
                Name=student.Name,
                Gender = student.Gender,
                DOB = student.DOB,
                JoiningDate = student.JoiningDate,
                CreatedBy= student.CreatedBy,

            };
            return AppResult<StudentDto>.Success(res);
        }
    }
}
