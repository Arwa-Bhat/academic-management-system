using AcademicManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Domain.DTO
{
    public class CourseDto
    {
        public Guid Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public int CourseCredits { get; set; }
        public int DurationYear;
        public static CourseDto Todto(Course course)
        {
            var courseDto = new CourseDto
            {
                Id = course.Id,
                CourseName=course.CourseName,
                CourseCode=course.CourseCode,
                CourseCredits=course.CourseCredits,
                DurationYear=course.DurationYear
            };
            return courseDto;

        }
    }
}
