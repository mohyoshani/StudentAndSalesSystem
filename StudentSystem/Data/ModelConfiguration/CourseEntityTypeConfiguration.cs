using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using StudentSystem.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace StudentSystem.Data.ModelConfiguration
{
    internal class CourseEntityTypeConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.CourseId).IsClustered(true);
            builder.Property(c => c.Name).HasMaxLength(80).IsUnicode(true);
            builder.Property(c => c.Description). IsUnicode(true).IsRequired(false);
            builder.HasData(
                new Course
                {
                    CourseId = 1,
                    Name = "C# Fundamentals",
                    Description = "Learn the basics of C# programming language.",
                    StartDate = new DateTime(2024, 7, 1),
                    EndDate = new DateTime(2024, 8, 31),
                    Price = 199.99m
                },
                new Course
                {
                    CourseId = 2,
                    Name = "ASP.NET Core Fundamentals",
                    Description = "Learn the basics of ASP.NET Core framework.",
                    StartDate = new DateTime(2024, 9, 1),
                    EndDate = new DateTime(2024, 10, 31),
                    Price = 299.99m
                },
                new Course
                {
                    CourseId = 3,
                    Name = "Entity Framework Core Fundamentals",
                    Description = "Learn the basics of Entity Framework Core.",
                    StartDate = new DateTime(2024, 11, 1),
                    EndDate = new DateTime(2024, 12, 31),
                    Price = 249.99m
                }
                );
        }
    }
}
