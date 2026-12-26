using AcademicManagementSystem.Domain.Entities;
using AcademicManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Domain.DTO
{
    public class StudentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public DateOnly DOB { get; set; }
        public DateTimeOffset JoiningDate { get; set; } = DateTimeOffset.Now;
        public int? CreatedBy { get; set; }
        public static StudentDto Todto(Student student)
        {
            var std = new StudentDto
            {
                Id= student.Id,
                Name= student.Name,
                Gender= student.Gender,
                DOB= student.DOB,
                JoiningDate= student.JoiningDate,
                CreatedBy= student.CreatedBy,
            };
            return std;
            
        }
    }
}
