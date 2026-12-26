using AcademicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Persistence.Configuration
{
    public class EmployeeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            // Table
            builder.ToTable("Employee", "Management");

            // Primary Key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("Id")
                .HasColumnType("uniqueidentifier")
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()");

            // FirstName
            builder.Property(x => x.FirstName)
                .HasColumnName("FirstName")
                .HasMaxLength(50)
                .IsRequired();

            // LastName
            builder.Property(x => x.LastName)
                .HasColumnName("LastName")
                .HasMaxLength(50)
                .IsRequired();

            // Email
            builder.Property(x => x.Email)
                .HasColumnName("Email")
                .HasMaxLength(50)
                .IsRequired();

            // PhoneNo
            builder.Property(x => x.PhoneNo)
                .HasColumnName("PhoneNo")
                .HasMaxLength(30)
                .IsRequired();

            // EmployeeCode
            builder.Property(x => x.EmployeeCode)
                .HasColumnName("EmployeeCode")
                .HasMaxLength(10)
                .IsRequired();

            // JoiningDate
            builder.Property(x => x.JoiningDate)
                .HasColumnName("JoiningDate")
                .HasColumnType("datetimeoffset")
                .IsRequired();

            // Designation
            builder.Property(x => x.Designation)
                .HasColumnName("Designation")
                .HasMaxLength(50)
                .IsRequired();

            // IsActive
            builder.Property(x => x.isActive)
                .HasColumnName("isActive")
                .HasDefaultValue(true)
                .IsRequired();

            // CreatedDate
            builder.Property(x => x.CraetedDate)
                .HasColumnName("CraetedDate")
                .HasColumnType("datetimeoffset")
                .IsRequired();

            // ModifiedDate
            builder.Property(x => x.ModifiesDate)
                .HasColumnName("ModifiesDate")
                .HasColumnType("datetimeoffset")
                .IsRequired(false);
        }
    }
}
