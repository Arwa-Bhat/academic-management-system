using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AcademicManagementSystem.Domain.Entities
{
    public class Subject
    {
        public Guid Id { get; set; }
        public string SubjectName { get; set; } = string.Empty;

        public string SubjectCode { get; set; } = string.Empty;

        public int SubjectCredits { get; set; }

        public int TotalMarks { get; set; }

        public int PassingMarks { get; set; }
        public Guid? SemesterId { get; set; }

        [ForeignKey(nameof(SemesterId))]
        public Semester Semester { get; set; }

    }
}
