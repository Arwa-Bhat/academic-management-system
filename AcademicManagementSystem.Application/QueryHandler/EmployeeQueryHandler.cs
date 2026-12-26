using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Application.Query;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.IdentityModel.Tokens.Experimental;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.QueryHandler
{
    public class EmployeeQueryHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetAllEmployeeQuery, AppResult<IEnumerable<EmployeeDto>>>,
        IRequestHandler<GetEmployeeByIdQuery,AppResult<EmployeeDto>>
    {
        public async Task<AppResult<IEnumerable<EmployeeDto>>> Handle(GetAllEmployeeQuery request, CancellationToken cancellationToken)
        {
            var employee = await employeeRepository.GetAllAsync();
            var empList=employee.Select(x => new EmployeeDto
            {
                FirstName=x.FirstName,
                LastName=x.LastName,
                PhoneNo=x.PhoneNo,
                Email=x.Email,
                EmployeeCode=x.EmployeeCode,
                JoiningDate=x.JoiningDate,
                Designation = x.Designation,
                isActive=   x.isActive,
                CraetedDate=x.CraetedDate,
                ModifiesDate=x.ModifiesDate,
                
            }).ToList();
            return AppResult<IEnumerable<EmployeeDto>>.Success(empList);
        }

        public async Task<AppResult<EmployeeDto>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var employee = await employeeRepository.GetById(request.id);
            EmployeeDto dto = new EmployeeDto
            {
                FirstName=employee.FirstName,
                LastName=employee.LastName,
                PhoneNo = employee.PhoneNo,
                Email = employee.Email,
                EmployeeCode = employee.EmployeeCode,
                JoiningDate = employee.JoiningDate,
                Designation = employee.Designation,
                isActive = employee.isActive,
                CraetedDate = employee.CraetedDate,
                ModifiesDate = employee.ModifiesDate,

            };
            return AppResult<EmployeeDto>.Success(dto);

        }
    }
}
