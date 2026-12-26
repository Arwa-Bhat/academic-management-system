using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Domain.Entities;
using AcademicManagementSystem.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Persistence.Repository
{
    public class DepartmentRepository(AppDbContext context):BaseRepository<Department>(context),IDepartmentRepository
    {
    }
}
