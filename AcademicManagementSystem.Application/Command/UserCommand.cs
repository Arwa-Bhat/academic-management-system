using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Command
{
    public  record AddUserCommand(UserDto user) : IRequest<AppResult<UserDto>> { }
    public  record UpdateUserCommand(UserDto user) : IRequest<AppResult<UserDto>> { }
    public  record DeleteUserCommand(Guid id):IRequest<AppResult<UserDto>> { }    
   
}
