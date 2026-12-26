using AcademicManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AcademicManagementSystem.Domain.DTO
{
    public class SubjectDto
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage ="SubjectName is required")]
        public string SubjectName { get; set; } = string.Empty;

        [Required(ErrorMessage ="SubjectCode is required")]
        public string SubjectCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "SubjectCredits is required")]
        public int SubjectCredits { get; set; }

        [Required(ErrorMessage = "TotalMarks is required")]
        public int TotalMarks { get; set; }

        [Required(ErrorMessage = "PassingMarks is required")]
        public int PassingMarks { get; set; }

        public Guid? SemesterId { get; set; }
        public  static SubjectDto ToDto(Subject subject)
        {
            var res = new SubjectDto
            {
                Id = Guid.CreateVersion7(),
                SubjectName = subject.SubjectName,
                SubjectCode = subject.SubjectCode,
                SubjectCredits = subject.SubjectCredits,
                TotalMarks = subject.TotalMarks,
                PassingMarks = subject.PassingMarks,
                SemesterId=subject.SemesterId
                
            };
            return res;
        }
    }
}
