using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Domain.Entities
{
    public class Department
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string DeptName { get; set; } = string.Empty;
        public string DeptLoc { get; set; } = string.Empty;
        public string DeptHod { get; set; } = string.Empty;
        public int? CreatedBy { get; set; } 
    }
}
