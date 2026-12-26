using AcademicManagementSystem.Application.Context;
using AcademicManagementSystem.Application.Encryption;
using AcademicManagementSystem.Application.IAAppEncryption;
using AcademicManagementSystem.Application.IContextAccessor;
using AcademicManagementSystem.Application.IJWTProviderinterface;
using AcademicManagementSystem.Application.JwtProvider;
using Microsoft.Extensions.DependencyInjection;

namespace AcademicManagementSystem.Application
{
    public static class Assembly
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddScoped<IAppEncryption, AppEncryption>();
            services.AddScoped<IJWTProvider, JWTProvider>();
            services.AddScoped<IContext, ContextAccessor>();
            return services;
        }
    }
}
