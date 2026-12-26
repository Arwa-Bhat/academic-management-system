using AcademicManagementSystem.Application.Command;
using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;

namespace AcademicManagementSystem.Application.Handler
{
    public class EmployeeCommandHandler(IEmployeeRepository employeeRepository) : IRequestHandler<AddEmployeeCommand, AppResult<EmployeeDto>>,
        IRequestHandler<UpdateEmployeeCommand, AppResult<EmployeeDto>>,
        IRequestHandler<DeleteEmployeeCommand, AppResult<EmployeeDto>>
    {
        public async Task<AppResult<EmployeeDto>> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
        {
            Employee emp = new Employee
            {
                Id = Guid.CreateVersion7(),
                FirstName = request.employee.FirstName,
                LastName = request.employee.LastName,
                Email = request.employee.Email,
                PhoneNo = request.employee.PhoneNo,
                EmployeeCode = request.employee.EmployeeCode,
                JoiningDate = DateTimeOffset.Now,
                Designation = request.employee.Designation,
                isActive = true,
                CraetedDate = DateTimeOffset.Now,
                ModifiesDate = DateTimeOffset.Now,

            };
            await employeeRepository.AddAsync(emp);
            var res = await employeeRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<EmployeeDto>.Success(EmployeeDto.ToDto(emp) , "Employee created successfully");
            }
            else
            {
                return AppResult<EmployeeDto>.Failure("Something went wrong");
            }
        }


        public async Task<AppResult<EmployeeDto>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await employeeRepository.GetById(request.employee.Id);
            employee.FirstName= request.employee.FirstName;
            employee.LastName= request.employee.LastName;
            employee.Email= request.employee.Email;
            employee.PhoneNo= request.employee.PhoneNo;
            employee.EmployeeCode=request.employee.EmployeeCode;
            employee.ModifiesDate= request.employee.ModifiesDate;

            await employeeRepository.UpdateAsync(employee);
            var res=await employeeRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<EmployeeDto>.Success(EmployeeDto.ToDto(employee), "Employee updated successfully");
            }
            else
            {
                return AppResult<EmployeeDto>.Failure("Something went wrong");
            }
        }

        public async Task<AppResult<EmployeeDto>> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await employeeRepository.GetById(request.id);
            await employeeRepository.DeleteAsync(employee);
            var res = await employeeRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<EmployeeDto>.Success(EmployeeDto.ToDto(employee), "Employee Deleted successfully");
            }
            else
            {
                return AppResult<EmployeeDto>.Failure("Something went wrong");

            }
        }
    }


}
