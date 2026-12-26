using AcademicManagementSystem.Application.Query;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.QueryHandler
{
    public class UserQueryHandler : IRequestHandler<GetAllUserQuery, AppResult<IEnumerable<UserDto>>>,
        IRequestHandler<GetUserByIdQuery, AppResult<UserDto>>
    {
        public Task<AppResult<IEnumerable<UserDto>>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<AppResult<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
