using AcademicManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Domain.DTO
{
    public class EmployeeDto
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        //Personal information
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;

        //Employee Information
        public string EmployeeCode { get; set; } = string.Empty;
        public DateTimeOffset JoiningDate { get; set; } = DateTimeOffset.Now;
        public string Designation { get; set; } = string.Empty;

        //Status
        public bool isActive { get; set; } = true;

        //Audit Information
        public DateTimeOffset CraetedDate { get; set; } = DateTimeOffset.Now;
        public DateTimeOffset? ModifiesDate { get; set; } = DateTimeOffset.Now;
        public static EmployeeDto ToDto(Employee employee)
        {
            var dto = new EmployeeDto
            {
                Id = Guid.CreateVersion7(),
                FirstName=employee.FirstName,
                LastName=employee.LastName,
                Email=employee.Email,
                PhoneNo=employee.PhoneNo,

                EmployeeCode=employee.EmployeeCode,
                JoiningDate =employee.JoiningDate,
                Designation =employee.Designation,

                isActive =employee.isActive,

                CraetedDate =employee.CraetedDate,
                ModifiesDate=employee.ModifiesDate,
            };

            return dto;
        }
    }
}
