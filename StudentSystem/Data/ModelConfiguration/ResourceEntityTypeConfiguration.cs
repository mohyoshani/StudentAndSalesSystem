using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using StudentSystem.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StudentSystem.Data.ModelConfiguration
{
    internal class ResourceEntityTypeConfiguration : IEntityTypeConfiguration<Resource>
    {
        public void Configure(EntityTypeBuilder<Resource> builder)
        {
            builder.HasKey(r => r.ResourceId).IsClustered(true);
            builder.Property(r => r.Name).HasMaxLength(50).IsUnicode(true);
            builder.Property(r => r.URL).IsUnicode(false);
            builder.Property(r => r.Type).HasConversion<string>().IsRequired(true);

            builder.HasData
                (
                new Resource
                {
                    ResourceId = 1,
                    Name = "Introduction to C#",
                    URL = "https://example.com/csharp-intro",
                    Type = ResourceType.Video,
                    CourseId = 1
                },
                new Resource
                {
                    ResourceId = 2,
                    Name = "ASP.NET Core Basics",
                    URL = "https://example.com/aspnet-core-basics",
                    Type = ResourceType.PDF,
                    CourseId = 2
                },
                new Resource
                {
                    ResourceId = 3,
                    Name = "Entity Framework Core Guide",
                    URL = "https://example.com/ef-core-guide",
                    Type = ResourceType.Compressed,
                    CourseId = 3
                }
                );
        }

    }
}