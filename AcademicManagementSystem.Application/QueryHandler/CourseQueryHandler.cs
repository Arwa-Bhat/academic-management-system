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
    public class CourseQueryHandler (ICourseRepository courseRepository): IRequestHandler<GetAllCourseQuery, AppResult<IEnumerable<CourseDto>>>,
         IRequestHandler<GetCourseByQuery, AppResult<CourseDto>>
    {
        private readonly ICourseRepository courseRepository = courseRepository;

        public async Task<AppResult<IEnumerable<CourseDto>>> Handle(GetAllCourseQuery request, CancellationToken cancellationToken)
        {
            var course = await courseRepository.GetAllAsync();
            var res=course.Select(x=>new CourseDto
            {
                Id= x.Id,
                CourseName  = x.CourseName,
                CourseCode = x.CourseCode,
                CourseCredits = x.CourseCredits,
                DurationYear    = x.DurationYear,

            }).ToList();
            return AppResult<IEnumerable<CourseDto>>.Success(res);
        }

        public async Task<AppResult<CourseDto>> Handle(GetCourseByQuery request, CancellationToken cancellationToken)
        {
            var course = await courseRepository.GetById(request.id);
            CourseDto courseDto = new CourseDto
            {
                Id= course.Id,
                CourseName =course.CourseName,
                CourseCode = course.CourseCode,
                CourseCredits=  course.CourseCredits,
                DurationYear    = course.DurationYear,
            };
            return AppResult<CourseDto>.Success(courseDto);
        }
    }
}
