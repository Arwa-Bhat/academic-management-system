using AcademicManagementSystem.Application.IContextAccessor;
using AcademicManagementSystem.Application.JwtProvider;
using Microsoft.AspNetCore.Http;

namespace AcademicManagementSystem.Application.Context
{
    public class ContextAccessor(IHttpContextAccessor context) : IContext
    {
        private readonly IHttpContextAccessor context = context;

        public Guid UserId()
        {
           var userid= context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == Userclaims.Id)!.Value;
            return Guid.Parse(userid);
        }

        public string UserName()
        {
            var username=context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == Userclaims.Username)!.Value;
            return username ?? string.Empty;
        }

        public string UserRole()
        {
            var userrole=context.HttpContext.User.Claims.FirstOrDefault(x=>x.Type== Userclaims.Role)!.Value;
            return userrole ?? string.Empty;
        }
    }
}
