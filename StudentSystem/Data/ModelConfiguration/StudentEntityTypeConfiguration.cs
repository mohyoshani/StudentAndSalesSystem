using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using StudentSystem.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StudentSystem.Data.ModelConfiguration
{
    internal class StudentEntityTypeConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id).IsClustered(true);
            builder.Property(s => s.Name).HasMaxLength(100).IsRequired(true).IsUnicode(true);
            builder.Property(s => s.PhoneNumber).HasMaxLength(10).IsRequired(false).IsUnicode(false);
            builder.Property(s => s.RegistrationDate).IsRequired(true);
            builder.Property(s => s.BirthDay).IsRequired(false);
            builder.HasData
            (
           new Student { Id = 1, Name = "Mohamed", PhoneNumber = "1234567890", RegistrationDate = new DateTime(2025, 11, 24), BirthDay = new DateTime(1994, 8, 23) },
            new Student { Id = 2, Name = "Aly", PhoneNumber = "0987654321", RegistrationDate = new DateTime(2026, 2, 14), BirthDay = new DateTime(2025, 7, 7) },
            new Student { Id = 3, Name = "Sara", PhoneNumber = null, RegistrationDate = new DateTime(2025, 12, 1), BirthDay = null }
            );
        }
    }
}
