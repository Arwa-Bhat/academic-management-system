using BCrypt.Net;
using AcademicManagementSystem.Application.IAAppEncryption;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.Encryption
{
    public class AppEncryption : IAppEncryption
    {
        public string GenerateSalt()
        {
           return BCrypt.Net.BCrypt.GenerateSalt();
        }

        public string HashPassword(string password, string salt)
        {
           return BCrypt.Net.BCrypt.HashPassword(password, salt);   
        }
    }
}
