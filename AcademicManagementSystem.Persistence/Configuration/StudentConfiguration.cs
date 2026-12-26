using AcademicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Persistence.Configuration
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Student", "Management");

            // Primary key
            builder.HasKey(s => s.Id);

            // Id configuration
            builder.Property(s => s.Id)
                .HasColumnType("uniqueidentifier");

            // Name configuration
            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            // Gender enum stored as integer
            builder.Property(s => s.Gender)
                .IsRequired()
                .HasConversion<int>();

            // Date of birth
            builder.Property(s => s.DOB)
                .HasColumnType("date")
                .IsRequired();

            // Joining date
            builder.Property(s => s.JoiningDate)
                .HasColumnType("datetimeoffset")
                .IsRequired();

            // CreatedBy is nullable
            builder.Property(s => s.CreatedBy)
                .IsRequired(false);

        }
    }
}
