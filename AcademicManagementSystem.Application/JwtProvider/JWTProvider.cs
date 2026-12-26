using AcademicManagementSystem.Application.IJWTProviderinterface;
using AcademicManagementSystem.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AcademicManagementSystem.Application.JwtProvider
{
    public class JWTProvider(IConfiguration configuration) : IJWTProvider
    {
        private readonly IConfiguration configuration = configuration;

        public string GenerateToken(User user)

        {
            var claims = new List<Claim>
            {
                new Claim(Userclaims.Id,user.Id.ToString()),
                new Claim(Userclaims.Username,user.UserName),
                new Claim(Userclaims.Role,user.Role.ToString()),
            };

            var key = Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!);

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow,
                Audience = configuration["Jwt:Audience"],
                Issuer = configuration["Jwt:Issuer"],
                SigningCredentials=new SigningCredentials(new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha256)
            };
            var jwtTokenHandler = new JwtSecurityTokenHandler();

            var token = jwtTokenHandler.CreateToken(descriptor);

            return jwtTokenHandler.WriteToken(token);
        }
    }
}
