using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Models;
namespace SalesSystem.Data.ModelConfiguration
{
    internal class SalesEntityTypeConfiguration : IEntityTypeConfiguration<Sales>
    {
        public void Configure(EntityTypeBuilder<Sales> builder)
        {
           builder.HasKey(s => s.SalesId).IsClustered(true);
              builder.Property(s => s.Date).HasDefaultValueSql("GETDATE()");
        }
    }
}
