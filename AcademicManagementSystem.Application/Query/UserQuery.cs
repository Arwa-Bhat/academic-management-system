using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;

namespace AcademicManagementSystem.Application.Query
{
    public record GetAllUserQuery : IRequest<AppResult<IEnumerable<UserDto>>> { }
    public record GetUserByIdQuery(Guid id) : IRequest<AppResult<UserDto>> { }
   
}
