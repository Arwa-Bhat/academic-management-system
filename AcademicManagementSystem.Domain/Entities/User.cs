using AcademicManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool isActive = true;
        public UserRole Role { get; set; } = UserRole.Customer;
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy = string.Empty;
    }
}
