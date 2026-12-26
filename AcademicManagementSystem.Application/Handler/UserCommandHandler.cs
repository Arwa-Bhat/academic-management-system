using AcademicManagementSystem.Application.Command;
using AcademicManagementSystem.Application.IAAppEncryption;
using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using AcademicManagementSystem.Domain.Entities;
using AcademicManagementSystem.Domain.Enums;
using MediatR;

namespace AcademicManagementSystem.Application.Handler
{
    public class UserCommandHandler (IUserRepository userRepository,IAppEncryption appEncryption): IRequestHandler<AddUserCommand, AppResult<UserDto>>,
        IRequestHandler<UpdateUserCommand, AppResult<UserDto>>,
        IRequestHandler<DeleteUserCommand, AppResult<UserDto>>
    {
        //signup
        public async Task<AppResult<UserDto>> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            var salt=appEncryption.GenerateSalt();
            var hashedPassword=appEncryption.HashPassword(request.user.PasswordHash, salt);
            var u=await userRepository.FindByAsync(x=>x.UserName==request.user.UserName);
            if (u.Any())
            {
                return AppResult<UserDto>.Failure("User already exists by this name");

            }
            User user = new User
            {
                UserName=request.user.UserName,
                PasswordHash= hashedPassword,
                Role=UserRole.Customer,
                CreatedBy=request.user.CreatedBy,
            };
            await userRepository.AddAsync(user);
            var res = await userRepository.SaveChangesAsync();
            if (res > 0)
            {
              
                return AppResult<UserDto>.Success(UserDto.ToDto(user), "User Added Successfully");
            }
            return AppResult<UserDto>.Failure("Something went wrong");
        }

        public Task<AppResult<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<AppResult<UserDto>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
