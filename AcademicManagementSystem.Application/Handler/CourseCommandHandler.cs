using AcademicManagementSystem.Application.Command;
using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace AcademicManagementSystem.Application.Handler
{
    public class CourseCommandHandler(ICourseRepository courseRepository) : IRequestHandler<AddCourseCommand, AppResult<CourseDto>>,
        IRequestHandler<UpdateCourseCommand, AppResult<CourseDto>>,
        IRequestHandler<DeleteCourseCommand, AppResult<CourseDto>>
    {
        private readonly ICourseRepository courseRepository = courseRepository;

        public async Task<AppResult<CourseDto>> Handle(AddCourseCommand request, CancellationToken cancellationToken)
        {
            Course course = new Course
            {
                Id = Guid.CreateVersion7(),
                CourseName = request.dto.CourseName,
                CourseCode = request.dto.CourseCode,
                CourseCredits = request.dto.CourseCredits,
                DurationYear = request.dto.DurationYear
            };
            await courseRepository.AddAsync(course);
            var res = await courseRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<CourseDto>.Success(CourseDto.Todto(course), "Course added successsfully");

            }
            else
            {
                return AppResult<CourseDto>.Failure("Something went wrong");
            }
        }

        public async Task<AppResult<CourseDto>> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await courseRepository.GetById(request.dto.Id);
            course.CourseName=request.dto.CourseName;
            course.CourseCode=request.dto.CourseCode;
            course.CourseCredits=request.dto.CourseCredits;
            course.DurationYear=request.dto.DurationYear;
            await courseRepository.UpdateAsync(course);
            var res = await courseRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<CourseDto>.Success(CourseDto.Todto(course), "Course Updated");

            }
            else
            {
                return AppResult<CourseDto>.Failure("Something went wrong");
            }
        }

        public async Task<AppResult<CourseDto>> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await courseRepository.GetById(request.id);
            await courseRepository.DeleteAsync(course);
            var res = await courseRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<CourseDto>.Success(CourseDto.Todto(course), "Course Deleted");

            }
            else
            {
                return AppResult<CourseDto>.Failure("Something went wrong");
            }
        }
    }
}
