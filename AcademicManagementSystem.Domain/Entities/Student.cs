using AcademicManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Gender Gender { get; set; } 
        public DateOnly DOB { get; set; }
        public DateTimeOffset JoiningDate { get; set; } = DateTimeOffset.Now;
        public int? CreatedBy { get; set; }

    }
}
