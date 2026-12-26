using AcademicManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Application.IJWTProviderinterface
{
    public interface IJWTProvider
    {
        public string GenerateToken(User user);
    }
}
