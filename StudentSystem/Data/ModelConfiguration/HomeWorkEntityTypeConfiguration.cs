using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using StudentSystem.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StudentSystem.Data.ModelConfiguration
{
    internal class HomeWorkEntityTypeConfiguration : IEntityTypeConfiguration<HomeWorkSubmission>
    {
        public void Configure(EntityTypeBuilder<HomeWorkSubmission> builder)
        {
            builder.HasKey(h => h.HomeWorkSubmissionId).IsClustered(true);
            builder.Property(h => h.Content).IsUnicode(false);
            builder.Property(h => h.Content).HasConversion<string>();

            builder.HasData(
                new HomeWorkSubmission
                {
                    HomeWorkSubmissionId = 1,
                    Content = "Programming",
                    Type = ContentType.Application,
                    SubmissionTime = new DateTime(2024, 6, 1),
                    StudentId = 1,
                    CourseId = 1
                },
                new HomeWorkSubmission
                {
                    HomeWorkSubmissionId = 2,
                    Content = "web development",
                    Type = ContentType.PDF,
                    SubmissionTime = new DateTime(2024, 6, 1),
                    StudentId = 2,
                    CourseId = 2
                },
                new HomeWorkSubmission
                {
                    HomeWorkSubmissionId = 3,
                    Content = "database",
                    Type = ContentType.Presentation,
                    SubmissionTime = new DateTime(2024, 6, 1),
                    StudentId = 3,
                    CourseId = 3
                }
                );
        }
    }
}
