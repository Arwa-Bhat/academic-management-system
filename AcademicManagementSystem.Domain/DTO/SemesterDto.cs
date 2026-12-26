using AcademicManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AcademicManagementSystem.Domain.DTO
{
    public class SemesterDto
    {
        public Guid Id { get; set; }
        public int SemesterNumber { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public Guid CourseId { get; set; }
        public static SemesterDto Todto(Semester semester)
        {
            var sem = new SemesterDto
            {
                Id= semester.Id,
                SemesterNumber = semester.SemesterNumber,
                SemesterName= semester.SemesterName,
                CourseId= semester.CourseId,
            };
            return sem;
            
        }

    }
}
