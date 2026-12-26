using AcademicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Persistence.Configuration
{
    public class SemesterConfiguration : IEntityTypeConfiguration<Semester>
    {
        public void Configure(EntityTypeBuilder<Semester> builder)
        {
            builder.ToTable("Semester", "Management");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .IsRequired();

            builder.Property(s => s.SemesterNumber)
                .IsRequired();

            builder.Property(s => s.SemesterName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(s => s.CourseId)
                .IsRequired();

            // Foreign key relationship with Course
            builder.HasOne(s => s.Course)
                .WithMany()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Restrict);


           
        }
    }
}
