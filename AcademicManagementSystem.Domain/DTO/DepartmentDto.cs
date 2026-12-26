using AcademicManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AcademicManagementSystem.Domain.DTO
{
    public class DepartmentDto
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        [Required]
        public string DeptName { get; set; } = string.Empty;
        [Required]
        public string DeptLoc { get; set; } = string.Empty;
        [Required]
        public string DeptHod { get; set; } = string.Empty;
        public int? CreatedBy { get; set; }

        public static DepartmentDto Todto(Department department)
        {
            var dept = new DepartmentDto
            {
                Id= department.Id,  
                DeptName=department.DeptName,
                DeptLoc=department.DeptLoc, 
                DeptHod=department.DeptHod,
                CreatedBy=department.CreatedBy,
            };
            return dept;
        }
    }
}
