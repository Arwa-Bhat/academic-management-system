using AcademicManagementSystem.Application.Command;
using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Handler
{
    public class DepartmentCommandHandler(IDepartmentRepository departmentRepository) : IRequestHandler<AddDepartmentCommand, AppResult<DepartmentDto>>,
         IRequestHandler<UpdateDepartmentCommand, AppResult<DepartmentDto>>,
         IRequestHandler<DeleteDepartmentCommand, AppResult<DepartmentDto>>

    {
        public async Task<AppResult<DepartmentDto>> Handle(AddDepartmentCommand request, CancellationToken cancellationToken)
        {
        
                var dept = new Department
                {
                    Id = Guid.CreateVersion7(),
                    DeptName = request.dto.DeptName,
                    DeptLoc = request.dto.DeptLoc,
                    DeptHod = request.dto.DeptHod,
                    CreatedBy = request.dto.CreatedBy
                };
                await departmentRepository.AddAsync(dept);
                var res = await departmentRepository.SaveChangesAsync();
                if (res > 0)
                {
                    return AppResult<DepartmentDto>.Success(DepartmentDto.Todto(dept), "DepartmentAdded successfully");
                }
                else
                {
                    return AppResult<DepartmentDto>.Failure("Something went wrong");
                }
       
     

        }

        public async Task<AppResult<DepartmentDto>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var dept = await departmentRepository.GetById(request.dto.Id);

            dept.DeptName= request.dto.DeptName;
            dept.DeptLoc= request.dto.DeptLoc;
            dept.DeptHod = request.dto.DeptHod;
            dept.CreatedBy= request.dto.CreatedBy;
            await departmentRepository.UpdateAsync(dept);
            var res = await departmentRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<DepartmentDto>.Success(DepartmentDto.Todto(dept), "Department Updated");
            }
            else
            {
                return AppResult<DepartmentDto>.Failure("Something went wrong");
            }


        }

        public async Task<AppResult<DepartmentDto>> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
        {
            var dept = await departmentRepository.GetById(request.id);
            await departmentRepository.DeleteAsync(dept);
            var res = await departmentRepository.SaveChangesAsync();
            if (res > 0)
            {
                return AppResult<DepartmentDto>.Success(DepartmentDto.Todto(dept), "Department deleted successfully");
            }
            else
            {
                return AppResult<DepartmentDto>.Failure("Something went wrong");
            }

        }
    }
}
