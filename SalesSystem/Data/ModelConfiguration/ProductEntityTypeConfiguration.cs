using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using SalesSystem.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace SalesSystem.Data.ModelConfiguration
{
    internal class ProductEntityTypeConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.ProductId).IsClustered(true);
            builder.Property(p => p.ProductName).HasMaxLength(50).IsUnicode(true);
            builder.Property(p => p.Quantity).HasColumnType("int").IsRequired(true);
            builder.Property(p => p.ProductDescription).HasMaxLength(200).IsUnicode(true);
        }
    }
}
