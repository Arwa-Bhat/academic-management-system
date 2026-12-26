using AcademicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Persistence.Configuration
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Course", "Management");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .HasColumnName("Id")
                .HasColumnType("uniqueidentifier")
                .IsRequired();

            builder.Property(c => c.CourseName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.CourseCode)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.CourseCredits)
                .IsRequired();

            builder.Property(c => c.DurationYear)
                .IsRequired();
        }

    }
    }

