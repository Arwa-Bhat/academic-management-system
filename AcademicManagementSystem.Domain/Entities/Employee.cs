using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AcademicManagementSystem.Domain.Entities
{
    public class Employee
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        //Personal information
        [Required(ErrorMessage = "FirstName is Required")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "LastName is Required")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is Required")]
        [RegularExpression("^[A-Za-z0-9.!#$%&'*+/=?^_`{|}~-]+@[A-Za-z0-9-]+(?:\\.[A-Za-z0-9-]+)+$",
         ErrorMessage ="Invalid Email Format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is Required")]
        [RegularExpression("^[6-9]\\d{9}$",ErrorMessage ="Enter 10 Digits Phone number")]
        public string PhoneNo { get; set; } = string.Empty;


        //Employee Information
        [Required]
        public string EmployeeCode { get; set; } = string.Empty;
        public DateTimeOffset JoiningDate { get; set; } = DateTimeOffset.Now;
        [Required]
        public string Designation { get; set; } = string.Empty;

        //Status
        public bool isActive { get; set; } = true;

        //Audit Information
        public DateTimeOffset CraetedDate { get; set; } = DateTimeOffset.Now;
        public DateTimeOffset? ModifiesDate { get; set; } = DateTimeOffset.Now;

    }
}
