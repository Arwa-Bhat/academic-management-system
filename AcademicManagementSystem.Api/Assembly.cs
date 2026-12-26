using AcademicManagementSystem.Application;
using AcademicManagementSystem.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AcademicManagementSystem.Api
{
    public static class Assembly
    {
        public static IServiceCollection AddApiService(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddControllers();
            services.AddPersistenceService(configuration);
            services.AddApplicationService();
            services.AddCors(option =>
                       option.AddPolicy("Ecommercepolicy", builder =>
                       {
                           builder.AllowAnyOrigin();
                           builder.AllowAnyHeader();
                           builder.AllowAnyMethod();
                       })
            );
            services.AddHttpContextAccessor();
            services.AddAuthentication(x =>
            {
                x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            x.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateAudience = true,
                ValidAudience= configuration["Jwt:Audience"],
                ValidateIssuer=true,
                ValidIssuer= configuration["Jwt: Issuer"],
                ValidateIssuerSigningKey = true,
                IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!))
            }
            );
          
            return services;
        }
    }
}
