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
    public class StudentCommandHandler(IStudentRepository studentRepository) : IRequestHandler<AddStudentCommand, AppResult<StudentDto>>,
        IRequestHandler<UpdateStudentCommand, AppResult<StudentDto>>,
        IRequestHandler<DeleteStudentCommand, AppResult<StudentDto>>
    {
        private readonly IStudentRepository studentRepository = studentRepository;

        public async Task<AppResult<StudentDto>> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            Student student = new Student
            {
                Id = Guid.CreateVersion7(),
                Name=request.dto.Name,
                Gender=request.dto.Gender,
                DOB=request.dto.DOB,
                CreatedBy=Convert.ToInt32( request.dto.CreatedBy)
            };
            await studentRepository.AddAsync(student);
            var res=await studentRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<StudentDto>.Success(StudentDto.Todto(student), "Student added successfully");
            }
            else
            {
                return AppResult<StudentDto>.Failure("Something went wrong");
            }



        }

        public async Task<AppResult<StudentDto>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await studentRepository.GetById(request.dto.Id);
            student.Name = request.dto.Name;
            student.Gender= request.dto.Gender;
            student.DOB = request.dto.DOB;
            student.JoiningDate = request.dto.JoiningDate;
            student.CreatedBy = Convert.ToInt32(request.dto.CreatedBy);
            await studentRepository.UpdateAsync(student);
            var res=await studentRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<StudentDto>.Success(StudentDto.Todto(student), "Student updated successfull");
            }
            else
            {
                return AppResult<StudentDto>.Failure("Something went wrong");
            }


        }

        public async Task<AppResult<StudentDto>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await studentRepository.GetById(request.id);
            await studentRepository.DeleteAsync(student);
            var res =await  studentRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<StudentDto>.Success(StudentDto.Todto(student), "Student deleted successfull");
            }
            else
            {
                return AppResult<StudentDto>.Failure("Something went wrong");
            }
        }
    }
}
