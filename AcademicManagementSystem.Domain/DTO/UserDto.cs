using AcademicManagementSystem.Domain.Entities;
using AcademicManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AcademicManagementSystem.Domain.DTO
{
    public class UserDto
    {
        
        public Guid Id { get; set; } = Guid.CreateVersion7();

        [Required(ErrorMessage ="Username is required")]
        public string UserName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required")]
        public string PasswordHash { get; set; } = string.Empty;
        public bool isActive = true;
        public UserRole Role { get; set; } = UserRole.Customer;
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy = string.Empty;

        public static UserDto ToDto(User user)
        {
            var dto = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                PasswordHash = user.PasswordHash,
                isActive = user.isActive,
                Role = user.Role,
                CreatedBy = user.CreatedBy,
                UpdatedBy = user.UpdatedBy,
            };
            return dto;
            
        }
    }
}
