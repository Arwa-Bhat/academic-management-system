using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AcademicManagementSystem.Domain.Entities
{
    public class Semester
    {
        public Guid Id { get; set; }
        public int SemesterNumber { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public Guid CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; } = null!;

//        CourseId stores the ID of the related course.
//Course allows you to access the related course's properties.

    }
}
