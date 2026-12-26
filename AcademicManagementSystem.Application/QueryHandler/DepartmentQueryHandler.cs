using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Application.Query;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;

namespace AcademicManagementSystem.Application.QueryHandler
{
    public class DepartmentQueryHandler(IDepartmentRepository departmentRepository) : IRequestHandler<GetAllDepartmentQuery, AppResult<IEnumerable<DepartmentDto>>>,
        IRequestHandler<GetDepartmentByIdQuery,AppResult<DepartmentDto>>
    {
        public async Task<AppResult<IEnumerable<DepartmentDto>>> Handle(GetAllDepartmentQuery request, CancellationToken cancellationToken)
        {
            var dept = await departmentRepository.GetAllAsync();
            var response = dept.Select(x => new DepartmentDto
            {
                Id = x.Id,
                DeptName = x.DeptName,
                DeptLoc = x.DeptLoc,
                DeptHod = x.DeptHod,
            }).ToList();
            return AppResult<IEnumerable<DepartmentDto>>.Success(response);


        }

        public async Task<AppResult<DepartmentDto>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
        {
            var dept = await departmentRepository.GetById(request.id);
            var res = new DepartmentDto
            {
                DeptName=dept.DeptName,
                DeptLoc=dept.DeptLoc,
                DeptHod=dept.DeptHod,
                CreatedBy=dept.CreatedBy,
            };
            return AppResult<DepartmentDto>.Success(res);
        }
    }
}
