using AcademicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Persistence.Configuration
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Department", "Management");

            // Primary Key
            builder.HasKey(d => d.Id);

            // Id
            builder.Property(d => d.Id)
                .HasColumnType("uniqueidentifier")
                .HasDefaultValueSql("NEWSEQUENTIALID()")
                .IsRequired();

            // Department Name
            builder.Property(d => d.DeptName)
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            // Department Location
            builder.Property(d => d.DeptLoc)
                .HasColumnType("nvarchar(200)")
                .HasMaxLength(200)
                .IsRequired();

            // Department HOD
            builder.Property(d => d.DeptHod)
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            // Created By
            builder.Property(d => d.CreatedBy)
                .HasColumnType("int")
                .IsRequired(false); 



        }
    }
}
