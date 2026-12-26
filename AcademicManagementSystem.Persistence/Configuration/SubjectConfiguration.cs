using AcademicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcademicManagementSystem.Persistence.Configuration
{
    public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            builder.ToTable("Subject", "Management");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .HasColumnName("Id")
                .IsRequired(true);

            builder.Property(x => x.SubjectName)
                .HasColumnName("SubjectName")
                .IsRequired(true);
            builder.Property(x => x.SubjectCode)
             .HasColumnName("SubjectCode")
             .IsRequired(true);
            builder.Property(x => x.SubjectCredits)
             .HasColumnName("SubjectCredits")
             .IsRequired(true);
            builder.Property(x => x.TotalMarks)
             .HasColumnName("TotalMarks")
             .IsRequired(true);
            builder.Property(x => x.PassingMarks)
             .HasColumnName("PassingMarks")
             .IsRequired(true);

            builder.Property(x => x.SemesterId)
                .HasColumnName("SemesterId")
                .IsRequired(false);

            builder.HasOne(x=>x.Semester).WithMany().HasForeignKey(x => x.SemesterId);
        


        }
    }
}
